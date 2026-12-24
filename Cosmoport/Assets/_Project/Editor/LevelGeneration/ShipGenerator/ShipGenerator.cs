using System;
using System.Collections.Generic;
using UnityEngine;

public class ShipGenerator
{
    private const float PositionTolerance = 0.001f;

    private readonly LevelObjectCatalog _objectCatalog;
    private readonly LevelTemplatePointCache _pointCache;
    private readonly PlacementPointSelector _pointSelector;
    private readonly RandomElementSelector _prefabSelector;
    private readonly SpawnTransformCalculator _transformCalculator;

    public ShipGenerator(LevelObjectCatalog objectCatalog, LevelTemplatePointCache pointCache, PlacementPointSelector pointSelector, RandomElementSelector prefabSelector, SpawnTransformCalculator transformCalculator)
    {
        _objectCatalog = objectCatalog;
        _pointCache = pointCache;
        _pointSelector = pointSelector;
        _prefabSelector = prefabSelector;
        _transformCalculator = transformCalculator;
    }

    public List<ShipSpawnData> Generate(LevelTemplate template, IReadOnlyList<LandingPadSpawnData> landingPads)
    {
        List<Transform> remainingPoints = new List<Transform>(_pointCache.GetPoints(template).ShipSpawnPoints);
        List<ShipSpawnData> spawnData = new List<ShipSpawnData>();

        foreach (LandingPadSpawnData landingPad in landingPads)
        {
            Ship prefab = SelectShipPrefab(landingPad.Prefab.ShipType);
            Transform spawnPoint = SelectSpawnPoint(template, remainingPoints, prefab.ShipType, landingPads);

            if (spawnPoint == null)
                return null;

            remainingPoints.Remove(spawnPoint);

            Vector3 position = _transformCalculator.CalculateLocalPosition(template.transform, spawnPoint.position);

            Quaternion rotation = _transformCalculator.CalculateRandomLocalRotation(template.transform, prefab.transform.rotation);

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
            Vector3 position = _transformCalculator.CalculateLocalPosition(template.transform, point.position);

            if (IsMatchingPadPosition(position, shipType, landingPads) == false)
                validPoints.Add(point);
        }

        return _pointSelector.SelectPoint(validPoints);
    }
}