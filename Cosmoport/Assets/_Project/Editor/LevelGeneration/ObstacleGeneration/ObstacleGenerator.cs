using System;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleGenerator
{
    private const int EmptyCollectionCount = 0;

    private readonly LevelObjectCatalog _objectCatalog;
    private readonly PlacementPointSelector _pointSelector;
    private readonly RandomElementSelector _prefabSelector;
    private readonly SpawnRotationGenerator _rotationGenerator;

    public ObstacleGenerator(LevelObjectCatalog objectCatalog, PlacementPointSelector pointSelector, RandomElementSelector prefabSelector, SpawnRotationGenerator rotationGenerator)
    {
        _objectCatalog = objectCatalog;
        _pointSelector = pointSelector;
        _prefabSelector = prefabSelector;
        _rotationGenerator = rotationGenerator;
    }

    public List<ObstacleSpawnData> Generate(LevelTemplate template, int obstacleCount)
    {
        List<Transform> selectedPoints = _pointSelector.SelectPoints(template.ObstaclePoints, obstacleCount);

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
            Vector3 position = template.transform.InverseTransformPoint(point.position);
            Quaternion rotation = _rotationGenerator.Generate(template.transform.rotation, prefab.transform.rotation);

            spawnData.Add(new ObstacleSpawnData(prefab, position, rotation));
        }

        return spawnData;
    }
}