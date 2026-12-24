using System;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleGenerator
{
    private const int EmptyCollectionCount = 0;

    private readonly LevelObjectCatalog _objectCatalog;
    private readonly LevelTemplatePointCache _pointCache;
    private readonly PlacementPointSelector _pointSelector;
    private readonly RandomElementSelector _prefabSelector;
    private readonly SpawnTransformCalculator _transformCalculator;

    public ObstacleGenerator(LevelObjectCatalog objectCatalog, LevelTemplatePointCache pointCache, PlacementPointSelector pointSelector, RandomElementSelector prefabSelector, SpawnTransformCalculator transformCalculator)
    {
        _objectCatalog = objectCatalog;
        _pointCache = pointCache;
        _pointSelector = pointSelector;
        _prefabSelector = prefabSelector;
        _transformCalculator = transformCalculator;
    }

    public List<ObstacleSpawnData> Generate(LevelTemplate template, int obstacleCount)
    {
        if (obstacleCount == EmptyCollectionCount)
            return new List<ObstacleSpawnData>();

        List<Transform> selectedPoints = _pointSelector.SelectPoints(_pointCache.GetPoints(template).ObstaclePoints, obstacleCount);

        return BuildSpawnData(template, selectedPoints, _objectCatalog.Obstacles);
    }

    private List<ObstacleSpawnData> BuildSpawnData(LevelTemplate template, IReadOnlyList<Transform> selectedPoints, IReadOnlyList<Obstacle> availablePrefabs)
    {
        if (selectedPoints.Count > EmptyCollectionCount && (availablePrefabs == null || availablePrefabs.Count == EmptyCollectionCount))
            throw new InvalidOperationException("No obstacle prefabs available.");

        List<ObstacleSpawnData> spawnData = new List<ObstacleSpawnData>();

        foreach (Transform point in selectedPoints)
        {
            Obstacle prefab = _prefabSelector.Select(availablePrefabs);
            Vector3 position = _transformCalculator.CalculateLocalPosition(template.transform, point.position);
            Quaternion rotation = _transformCalculator.CalculateRandomLocalRotation(template.transform, prefab.transform.rotation);

            spawnData.Add(new ObstacleSpawnData(prefab, position, rotation));
        }

        return spawnData;
    }
}