using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ShipPadBalanceConstraintTest
{
    private const int RepeatedObjectCount = 9;
    private const int MinimumColorCount = 2;

    private readonly ShipPadBalanceConstraint _constraint = new ShipPadBalanceConstraint();

    private int _passedTests;
    private int _failedTests;

    [MenuItem("Tools/Cosmoport/Test Ship Pad Balance")]
    private static void Run()
    {
        LevelObjectCatalog catalog = Selection.activeObject as LevelObjectCatalog;

        if (catalog == null)
        {
            Debug.LogError("Select LevelObjectCatalog in the Project window.");
            return;
        }

        ShipPadBalanceConstraintTest test = new ShipPadBalanceConstraintTest();

        test.RunTests(catalog);
    }

    private void RunTests(LevelObjectCatalog catalog)
    {
        if (catalog.Ships.Count == 0 || catalog.LandingPads.Count == 0)
        {
            Debug.LogError("LevelObjectCatalog contains empty prefab collections.");
            return;
        }

        LevelTemplate template = FindTemplate();

        if (template == null)
        {
            Debug.LogError("Level template not found.");
            return;
        }

        TestEmptyCollections(template, catalog);
        TestSingleColor(template, catalog);
        TestMixedColors(template, catalog);

        Debug.Log($"Ship pad balance testing completed. Passed: {_passedTests}. Failed: {_failedTests}.");
    }

    private LevelTemplate FindTemplate()
    {
        string[] configGuids = AssetDatabase.FindAssets("t:LevelGenerationConfig");

        foreach (string guid in configGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            LevelGenerationConfig config = AssetDatabase.LoadAssetAtPath<LevelGenerationConfig>(path);

            if (config != null && config.Template != null)
                return config.Template;
        }

        return null;
    }

    private void TestEmptyCollections(LevelTemplate template, LevelObjectCatalog catalog)
    {
        Check(template, Array.Empty<Ship>(), Array.Empty<LandingPad>(), true, "Both collections empty");

        foreach (Ship ship in catalog.Ships)
        {
            Check(template, new Ship[] { ship }, Array.Empty<LandingPad>(), false, $"{ship.name} | No landing pads");
        }

        foreach (LandingPad landingPad in catalog.LandingPads)
        {
            Check(template, Array.Empty<Ship>(), new LandingPad[] { landingPad }, false, $"{landingPad.name} | No ships");
        }
    }

    private void TestSingleColor(LevelTemplate template, LevelObjectCatalog catalog)
    {
        foreach (Ship ship in catalog.Ships)
        {
            foreach (LandingPad landingPad in catalog.LandingPads)
            {
                string description = $"{ship.name} | {landingPad.name}";

                bool matchingType = ship.ShipType == landingPad.ShipType;

                Check(template, new Ship[] { ship }, new LandingPad[] { landingPad }, matchingType, $"{description} | Single pair");

                if (matchingType == false)
                    continue;

                Check(template, new Ship[] { ship, ship }, new LandingPad[] { landingPad, landingPad }, true, $"{description} | Equal repeated colors");

                Check(template, new Ship[] { ship, ship }, new LandingPad[] { landingPad }, false, $"{description} | Extra ship");

                Check(template, new Ship[] { ship }, new LandingPad[] { landingPad, landingPad }, false, $"{description} | Extra landing pad");

                Ship[] repeatedShips = CreateRepeatedPrefabs(ship, RepeatedObjectCount);

                LandingPad[] repeatedLandingPads = CreateRepeatedPrefabs(landingPad, RepeatedObjectCount);

                Check(template, repeatedShips, repeatedLandingPads, true, $"{description} | Multiple matching objects");
            }
        }
    }

    private void TestMixedColors(LevelTemplate template, LevelObjectCatalog catalog)
    {
        List<Ship> ships = new List<Ship>();
        List<LandingPad> landingPads = new List<LandingPad>();

        HashSet<ShipType> addedTypes = new HashSet<ShipType>();

        foreach (Ship ship in catalog.Ships)
        {
            if (addedTypes.Add(ship.ShipType) == false)
                continue;

            LandingPad landingPad = FindMatchingLandingPad(ship, catalog.LandingPads);

            if (landingPad == null)
            {
                _failedTests++;

                Debug.LogError($"Matching landing pad not found for {ship.name}.");

                continue;
            }

            ships.Add(ship);
            landingPads.Add(landingPad);
        }

        if (ships.Count < MinimumColorCount)
        {
            _failedTests++;

            Debug.LogError("Not enough matching colors for mixed color testing.");

            return;
        }

        for (int i = 0; i < ships.Count; i++)
        {
            for (int j = i + 1; j < ships.Count; j++)
            {
                TestColorPair(template, ships[i], ships[j], landingPads[i], landingPads[j]);
            }
        }

        landingPads.Reverse();

        Check(template, ships, landingPads, true, "All matching colors in different order");
    }

    private void TestColorPair(LevelTemplate template, Ship firstShip, Ship secondShip, LandingPad firstPad, LandingPad secondPad)
    {
        string description = $"{firstShip.ShipType} | {secondShip.ShipType}";

        Check(template, new Ship[] { firstShip, secondShip }, new LandingPad[] { secondPad, firstPad }, true, $"{description} | Balanced colors");

        Check(template, new Ship[] { firstShip, firstShip, secondShip }, new LandingPad[] { firstPad, secondPad, secondPad }, false, $"{description} | Equal total but different color counts");

        Check(template, new Ship[] { firstShip, secondShip }, new LandingPad[] { firstPad, firstPad }, false, $"{description} | Missing landing pad color");

        Check(template, new Ship[] { firstShip, firstShip }, new LandingPad[] { firstPad, secondPad }, false, $"{description} | Missing ship color");
    }

    private LandingPad FindMatchingLandingPad(Ship ship, IReadOnlyList<LandingPad> landingPads)
    {
        foreach (LandingPad landingPad in landingPads)
        {
            if (landingPad.ShipType == ship.ShipType)
                return landingPad;
        }

        return null;
    }

    private T[] CreateRepeatedPrefabs<T>(T prefab, int count)
    {
        T[] prefabs = new T[count];

        for (int i = 0; i < count; i++)
            prefabs[i] = prefab;

        return prefabs;
    }

    private List<ShipSpawnData> CreateShipSpawnData(IReadOnlyList<Ship> prefabs)
    {
        List<ShipSpawnData> ships = new List<ShipSpawnData>();

        foreach (Ship prefab in prefabs)
        {
            ShipSpawnData spawnData = new ShipSpawnData(prefab, Vector3.zero, Quaternion.identity);

            ships.Add(spawnData);
        }

        return ships;
    }

    private List<LandingPadSpawnData> CreateLandingPadSpawnData(IReadOnlyList<LandingPad> prefabs)
    {
        List<LandingPadSpawnData> landingPads = new List<LandingPadSpawnData>();

        foreach (LandingPad prefab in prefabs)
        {
            LandingPadSpawnData spawnData = new LandingPadSpawnData(prefab, Vector3.zero);

            landingPads.Add(spawnData);
        }

        return landingPads;
    }

    private void Check(LevelTemplate template, IReadOnlyList<Ship> shipPrefabs, IReadOnlyList<LandingPad> landingPadPrefabs, bool expectedResult, string description)
    {
        List<ShipSpawnData> ships = CreateShipSpawnData(shipPrefabs);

        List<LandingPadSpawnData> landingPads = CreateLandingPadSpawnData(landingPadPrefabs);

        LevelGenerationContext context = new LevelGenerationContext(template, ships, landingPads, Array.Empty<ObstacleSpawnData>());

        bool actualResult = _constraint.Validate(context);

        if (actualResult == expectedResult)
        {
            _passedTests++;
            return;
        }

        _failedTests++;

        Debug.LogError($"{description}. Expected: {expectedResult}. Actual: {actualResult}.");
    }
}