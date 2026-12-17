using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ShipSpawnConstraintTest
{
    private const float HalfSizeMultiplier = 0.5f;
    private const float Clearance = 0.05f;
    private const float FarDistance = 10f;
    private const float HeightOffset = 10f;

    private readonly float[] _testAngles = { 0f, 45f, 90f, 135f };

    private readonly Vector3[] _testDirections =
    {
        Vector3.right,
        Vector3.forward,
        (Vector3.right + Vector3.forward).normalized
    };

    private readonly ShipSpawnConstraint _constraint;

    private int _passedTests;
    private int _failedTests;

    public ShipSpawnConstraintTest()
    {
        ObjectPairChecker pairChecker = new ObjectPairChecker();
        ShipCollisionCenterCalculator centerCalculator = new ShipCollisionCenterCalculator();
        BoxColliderGeometryCalculator boxGeometryCalculator = new BoxColliderGeometryCalculator();
        CircleBoxDistanceCalculator circleBoxDistanceCalculator = new CircleBoxDistanceCalculator();

        _constraint = new ShipSpawnConstraint(pairChecker, centerCalculator, boxGeometryCalculator, circleBoxDistanceCalculator);
    }

    [MenuItem("Tools/Cosmoport/Test Ship Spawn")]
    private static void Run()
    {
        LevelObjectCatalog catalog = Selection.activeObject as LevelObjectCatalog;

        if (catalog == null)
        {
            Debug.LogError("Select LevelObjectCatalog in the Project window.");
            return;
        }

        ShipSpawnConstraintTest test = new ShipSpawnConstraintTest();

        test.RunTests(catalog);
    }

    private void RunTests(LevelObjectCatalog catalog)
    {
        if (catalog.Ships.Count == 0 || catalog.LandingPads.Count == 0)
        {
            Debug.LogError("LevelObjectCatalog contains empty prefab collections.");
            return;
        }

        string[] configGuids = AssetDatabase.FindAssets("t:LevelGenerationConfig");

        HashSet<LevelTemplate> testedTemplates = new HashSet<LevelTemplate>();

        foreach (string guid in configGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            LevelGenerationConfig config = AssetDatabase.LoadAssetAtPath<LevelGenerationConfig>(path);

            if (config == null || config.Template == null)
                continue;

            if (testedTemplates.Add(config.Template) == false)
                continue;

            TestTemplate(config.Template, catalog);
        }

        if (testedTemplates.Count == 0)
        {
            Debug.LogError("No level templates found.");
            return;
        }

        Debug.Log($"Ship spawn testing completed. Templates: {testedTemplates.Count}. Passed: {_passedTests}. Failed: {_failedTests}.");
    }

    private void TestTemplate(LevelTemplate template, LevelObjectCatalog catalog)
    {
        TestEmptyCollections(template, catalog);

        foreach (Ship ship in catalog.Ships)
        {
            foreach (LandingPad landingPad in catalog.LandingPads)
            {
                foreach (float angle in _testAngles)
                {
                    foreach (Vector3 direction in _testDirections)
                    {
                        TestPair(template, ship, landingPad, angle, direction);
                    }
                }
            }

            TestMultipleObjects(template, ship, catalog.LandingPads);
        }
    }

    private void TestPair(LevelTemplate template, Ship ship, LandingPad landingPad, float angle, Vector3 direction)
    {
        Vector3 padCenter = template.transform.position;

        LandingPadSpawnData padData = CreateLandingPadData(template, landingPad, padCenter);

        Vector3 padSupport = CalculatePadSupport(landingPad, direction);

        float shipRadius = ship.CollisionArea.Radius;

        Vector3 contactOffset = padSupport + direction * shipRadius;

        bool overlapAllowed = ship.ShipType != landingPad.ShipType;

        string description = $"{template.name} | {ship.name} | {landingPad.name} | Rotation: {angle} | Direction: {direction}";

        // Complete horizontal overlap.
        CheckPair(template, ship, padData, padCenter, angle, overlapAllowed, $"{description} | Full overlap");

        // Partial overlap.
        Vector3 partialOffset = contactOffset - direction * (shipRadius * HalfSizeMultiplier);

        CheckPair(template, ship, padData, padCenter + partialOffset, angle, overlapAllowed, $"{description} | Partial overlap");

        // Exact contact.
        CheckPair(template, ship, padData, padCenter + contactOffset, angle, overlapAllowed, $"{description} | Exact contact");

        // No overlap.
        Vector3 separatedOffset = contactOffset + direction * Clearance;

        CheckPair(template, ship, padData, padCenter + separatedOffset, angle, true, $"{description} | No overlap");

        // Horizontal overlap at different heights.
        Vector3 heightOffset = Vector3.up * HeightOffset;

        CheckPair(template, ship, padData, padCenter + heightOffset, angle, overlapAllowed, $"{description} | Different height overlap");

        // No horizontal overlap at different heights.
        CheckPair(template, ship, padData, padCenter + separatedOffset + heightOffset, angle, true, $"{description} | Different height no overlap");
    }

    private void CheckPair(LevelTemplate template, Ship ship, LandingPadSpawnData landingPad, Vector3 shipCenter, float angle, bool expectedResult, string description)
    {
        ShipSpawnData shipData = CreateShipData(template, ship, shipCenter, angle);

        Check(template, new ShipSpawnData[] { shipData }, new LandingPadSpawnData[] { landingPad }, expectedResult, description);
    }

    private ShipSpawnData CreateShipData(LevelTemplate template, Ship ship, Vector3 worldCenter, float angle)
    {
        Transform prefabTransform = ship.transform;

        Quaternion rotationOffset = Quaternion.AngleAxis(angle, Vector3.up);

        Vector3 centerOffset = ship.CollisionArea.transform.position - prefabTransform.position;

        Vector3 worldPosition = worldCenter - rotationOffset * centerOffset;

        Vector3 localPosition = template.transform.InverseTransformPoint(worldPosition);

        Quaternion worldRotation = rotationOffset * prefabTransform.rotation;

        Quaternion localRotation = Quaternion.Inverse(template.transform.rotation) * worldRotation;

        return new ShipSpawnData(ship, localPosition, localRotation);
    }

    private LandingPadSpawnData CreateLandingPadData(LevelTemplate template, LandingPad landingPad, Vector3 worldCenter)
    {
        BoxCollider collider = GetLandingPadCollider(landingPad);

        Vector3 colliderCenter = collider.transform.TransformPoint(collider.center);

        Vector3 centerOffset = colliderCenter - landingPad.transform.position;

        Vector3 worldPosition = worldCenter - centerOffset;

        Vector3 localPosition = template.transform.InverseTransformPoint(worldPosition);

        return new LandingPadSpawnData(landingPad, localPosition);
    }

    private Vector3 CalculatePadSupport(LandingPad landingPad, Vector3 direction)
    {
        BoxCollider collider = GetLandingPadCollider(landingPad);

        Vector3 halfSize = collider.size * HalfSizeMultiplier;

        Vector3 rightExtent = collider.transform.TransformVector(Vector3.right * halfSize.x);

        Vector3 upExtent = collider.transform.TransformVector(Vector3.up * halfSize.y);

        Vector3 forwardExtent = collider.transform.TransformVector(Vector3.forward * halfSize.z);

        Vector3 support = GetSupport(rightExtent, direction) + GetSupport(upExtent, direction) + GetSupport(forwardExtent, direction);

        support.y = 0f;

        return support;
    }

    private Vector3 GetSupport(Vector3 extent, Vector3 direction)
    {
        float projection = Vector3.Dot(extent, direction);

        if (projection > 0f)
            return extent;

        if (projection < 0f)
            return -extent;

        return Vector3.zero;
    }

    private BoxCollider GetLandingPadCollider(LandingPad landingPad)
    {
        if (landingPad.LandingArea.TryGetComponent(out BoxCollider collider) == false)
            throw new InvalidOperationException($"Landing pad collider not found: {landingPad.name}");

        return collider;
    }

    private void TestEmptyCollections(LevelTemplate template, LevelObjectCatalog catalog)
    {
        Vector3 center = template.transform.position;

        ShipSpawnData ship = CreateShipData(template, catalog.Ships[0], center, 0f);

        LandingPadSpawnData landingPad = CreateLandingPadData(template, catalog.LandingPads[0], center);

        Check(template, Array.Empty<ShipSpawnData>(), Array.Empty<LandingPadSpawnData>(), true, $"{template.name} | Empty collections");

        Check(template, new ShipSpawnData[] { ship }, Array.Empty<LandingPadSpawnData>(), true, $"{template.name} | No landing pads");

        Check(template, Array.Empty<ShipSpawnData>(), new LandingPadSpawnData[] { landingPad }, true, $"{template.name} | No ships");
    }

    private void TestMultipleObjects(LevelTemplate template, Ship ship, IReadOnlyList<LandingPad> landingPads)
    {
        LandingPad matchingPad = null;
        LandingPad differentPad = null;

        foreach (LandingPad landingPad in landingPads)
        {
            if (landingPad.ShipType == ship.ShipType)
                matchingPad = landingPad;
            else
                differentPad = landingPad;
        }

        if (matchingPad == null || differentPad == null)
        {
            _failedTests++;

            Debug.LogError($"Cannot test multiple landing pads for {ship.name}.");

            return;
        }

        Vector3 center = template.transform.position;

        Vector3 support = CalculatePadSupport(matchingPad, Vector3.right);

        Vector3 farCenter = center + support + Vector3.right * (ship.CollisionArea.Radius + FarDistance);

        ShipSpawnData overlappingShip = CreateShipData(template, ship, center, 0f);

        ShipSpawnData separatedShip = CreateShipData(template, ship, farCenter, 0f);

        LandingPadSpawnData matchingNear = CreateLandingPadData(template, matchingPad, center);

        LandingPadSpawnData matchingFar = CreateLandingPadData(template, matchingPad, farCenter);

        LandingPadSpawnData differentNear = CreateLandingPadData(template, differentPad, center);

        string description = $"{template.name} | {ship.name}";

        Check(template, new ShipSpawnData[] { overlappingShip }, new LandingPadSpawnData[] { differentNear, matchingFar }, true, $"{description} | Different color overlap allowed");

        Check(template, new ShipSpawnData[] { overlappingShip }, new LandingPadSpawnData[] { differentNear, matchingNear }, false, $"{description} | Matching color overlap among multiple pads");

        Check(template, new ShipSpawnData[] { separatedShip, overlappingShip }, new LandingPadSpawnData[] { matchingNear }, false, $"{description} | Invalid ship among multiple ships");

        Check(template, new ShipSpawnData[] { separatedShip, separatedShip }, new LandingPadSpawnData[] { matchingNear }, true, $"{description} | All ships outside matching pad");
    }

    private void Check(LevelTemplate template, IReadOnlyList<ShipSpawnData> ships, IReadOnlyList<LandingPadSpawnData> landingPads, bool expectedResult, string description)
    {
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