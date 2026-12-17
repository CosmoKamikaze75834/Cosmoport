using System;
using System.Collections.Generic;
using UnityEngine;

public class LandingPadGenerator
{
    private const int EmptyCollectionCount = 0;

    private readonly LevelObjectCatalog _objectCatalog;
    private readonly PlacementPointSelector _pointSelector;
    private readonly RandomElementSelector _prefabSelector;

    public LandingPadGenerator(LevelObjectCatalog objectCatalog, PlacementPointSelector pointSelector, RandomElementSelector prefabSelector)
    {
        _objectCatalog = objectCatalog;
        _pointSelector = pointSelector;
        _prefabSelector = prefabSelector;
    }

    public List<LandingPadSpawnData> Generate(LevelGenerationPreparationResult preparationResult)
    {
        LevelTemplate template = preparationResult.Template;
        int landingPadCount = preparationResult.Parameters.ShipCount;

        List<Transform> selectedPoints = _pointSelector.SelectPoints(template.LandingPadPoints, landingPadCount);

        return BuildSpawnData(template, selectedPoints, _objectCatalog.LandingPads);
    }

    private List<LandingPadSpawnData> BuildSpawnData(LevelTemplate template, IReadOnlyList<Transform> selectedPoints, IReadOnlyList<LandingPad> availablePrefabs)
    {
        if (selectedPoints.Count > EmptyCollectionCount && (availablePrefabs == null || availablePrefabs.Count == EmptyCollectionCount))
            throw new InvalidOperationException("No landing pad prefabs available.");

        List<LandingPadSpawnData> spawnData = new List<LandingPadSpawnData>();

        foreach (Transform point in selectedPoints)
        {
            LandingPad prefab = _prefabSelector.Select(availablePrefabs);
            Vector3 position = template.transform.InverseTransformPoint(point.position);

            spawnData.Add(new LandingPadSpawnData(prefab, position));
        }

        return spawnData;
    }
}