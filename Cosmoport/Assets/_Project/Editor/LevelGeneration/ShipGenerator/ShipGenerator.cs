using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ShipGenerator
{
    private const int FirstIndex = 0;
    private const int EmptyCount = 0;

    private const float PositionTolerance = 0.001f;
    private const float MinRotationAngle = 0f;
    private const float MaxRotationAngle = 360f;

    private readonly LevelObjectCatalog _objectCatalog;

    public ShipGenerator(LevelObjectCatalog objectCatalog)
    {
        _objectCatalog = objectCatalog;
    }

    public List<ShipSpawnData> Generate(LevelTemplate template, IReadOnlyList<LandingPadSpawnData> landingPads)
    {
        List<Transform> remainingPoints = new List<Transform>(template.ShipSpawnPoints);
        List<ShipSpawnData> spawnData = new List<ShipSpawnData>();

        foreach (LandingPadSpawnData landingPad in landingPads)
        {
            Ship prefab = SelectShipPrefab(landingPad.Prefab.ShipType);
            Transform spawnPoint = SelectSpawnPoint(template, remainingPoints, prefab.ShipType, landingPads);

            if (spawnPoint == null)
                return null;

            remainingPoints.Remove(spawnPoint);

            Vector3 position = template.transform.InverseTransformPoint(spawnPoint.position);

            Quaternion rotation = GenerateSpawnRotation(template, prefab);

            spawnData.Add(new ShipSpawnData(prefab, position, rotation));
        }

        return spawnData;
    }

    private Quaternion GenerateSpawnRotation(LevelTemplate template, Ship prefab)
    {
        float angle = Random.Range(MinRotationAngle, MaxRotationAngle);
        Quaternion worldRotation = Quaternion.AngleAxis(angle, Vector3.up) * prefab.transform.rotation;

        return Quaternion.Inverse(template.transform.rotation) * worldRotation;
    }

    private Ship SelectShipPrefab(ShipType shipType)
    {
        List<Ship> matchingPrefabs = new List<Ship>();

        foreach (Ship prefab in _objectCatalog.Ships)
        {
            if (prefab.ShipType == shipType)
                matchingPrefabs.Add(prefab);
        }

        if (matchingPrefabs.Count == EmptyCount)
            throw new InvalidOperationException($"No ship prefab found for type {shipType}.");

        int randomIndex = Random.Range(FirstIndex, matchingPrefabs.Count);

        return matchingPrefabs[randomIndex];
    }

    private bool IsMatchingPadPosition(Vector3 position, ShipType shipType, IReadOnlyList<LandingPadSpawnData> landingPads)
    {
        foreach (LandingPadSpawnData landingPad in landingPads)
        {
            if (landingPad.Prefab.ShipType == shipType && Vector3.Distance(position, landingPad.Position) <= PositionTolerance)
                return true;
        }

        return false;
    }

    private Transform SelectSpawnPoint(LevelTemplate template, IReadOnlyList<Transform> remainingPoints, ShipType shipType, IReadOnlyList<LandingPadSpawnData> landingPads)
    {
        List<Transform> validPoints = new List<Transform>();

        foreach (Transform point in remainingPoints)
        {
            Vector3 position = template.transform.InverseTransformPoint(point.position);

            if (IsMatchingPadPosition(position, shipType, landingPads) == false)
                validPoints.Add(point);
        }

        if (validPoints.Count == EmptyCount)
            return null;

        int randomIndex = Random.Range(FirstIndex, validPoints.Count);

        return validPoints[randomIndex];
    }
}