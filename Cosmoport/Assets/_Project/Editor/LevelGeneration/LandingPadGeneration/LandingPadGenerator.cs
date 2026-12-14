using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class LandingPadGenerator
{
    private const int FirstIndex = 0;
    private const int MinLandingPadCount = 0;
    private const int EmptyCollectionCount = 0;

    private readonly LevelObjectCatalog _objectCatalog;

    public LandingPadGenerator(LevelObjectCatalog objectCatalog)
    {
        _objectCatalog = objectCatalog;
    }

    public List<LandingPadSpawnData> Generate(LevelGenerationPreparationResult preparationResult)
    {
        LevelTemplate template = preparationResult.Template;
        int landingPadCount = preparationResult.Parameters.ShipCount;

        List<Transform> selectedPoints = SelectPlacementPoints(template.LandingPadPoints, landingPadCount);

        return BuildSpawnData(template, selectedPoints, _objectCatalog.LandingPads);
    }

    private List<Transform> SelectPlacementPoints(IReadOnlyList<Transform> availablePoints, int landingPadCount)
    {
        if (landingPadCount < MinLandingPadCount)
            throw new ArgumentOutOfRangeException(nameof(landingPadCount));

        if (availablePoints.Count < landingPadCount)
            throw new InvalidOperationException("Not enough landing pad placement points.");

        List<Transform> remainingPoints = new List<Transform>(availablePoints);
        List<Transform> selectedPoints = new List<Transform>();

        while (selectedPoints.Count < landingPadCount)
        {
            int randomIndex = Random.Range(FirstIndex, remainingPoints.Count);

            selectedPoints.Add(remainingPoints[randomIndex]);
            remainingPoints.RemoveAt(randomIndex);
        }

        return selectedPoints;
    }

    private LandingPad SelectRandomPrefab(IReadOnlyList<LandingPad> availablePrefabs)
    {
        int randomIndex = Random.Range(FirstIndex, availablePrefabs.Count);

        return availablePrefabs[randomIndex];
    }

    private List<LandingPadSpawnData> BuildSpawnData(LevelTemplate template, IReadOnlyList<Transform> selectedPoints, IReadOnlyList<LandingPad> availablePrefabs)
    {
        if (selectedPoints.Count > EmptyCollectionCount && (availablePrefabs == null || availablePrefabs.Count == EmptyCollectionCount))
            throw new InvalidOperationException("No landing pad prefabs available.");

        List<LandingPadSpawnData> spawnData = new List<LandingPadSpawnData>();

        foreach (Transform point in selectedPoints)
        {
            LandingPad prefab = SelectRandomPrefab(availablePrefabs);
            Vector3 position = template.transform.InverseTransformPoint(point.position);

            spawnData.Add(new LandingPadSpawnData(prefab, position));
        }

        return spawnData;
    }
}