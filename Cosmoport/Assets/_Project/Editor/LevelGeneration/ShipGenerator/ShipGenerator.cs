using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ShipGenerator
{
    private const float PositionTolerance = 0.001f;

    private readonly LevelObjectCatalog _objectCatalog;
    private readonly PlacementPointSelector _pointSelector;
    private readonly RandomElementSelector _prefabSelector;
    private readonly SpawnRotationGenerator _rotationGenerator;

    public ShipGenerator(LevelObjectCatalog objectCatalog, PlacementPointSelector pointSelector, RandomElementSelector prefabSelector, SpawnRotationGenerator rotationGenerator)
    {
        _objectCatalog = objectCatalog;
        _pointSelector = pointSelector;
        _prefabSelector = prefabSelector;
        _rotationGenerator = rotationGenerator;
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

            Quaternion rotation = _rotationGenerator.Generate(template.transform.rotation, prefab.transform.rotation);

            spawnData.Add(new ShipSpawnData(prefab, position, rotation));
        }

        return spawnData;
    }

    private Ship SelectShipPrefab(ShipType shipType)
    {
        List<Ship> matchingPrefabs = new List<Ship>();

        foreach (Ship prefab in _objectCatalog.Ships)
        {
            if (prefab.ShipType == shipType)
                matchingPrefabs.Add(prefab);
        }

        return _prefabSelector.Select(matchingPrefabs);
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

        return _pointSelector.SelectPoint(validPoints);
    }
}