using System;
using System.Collections.Generic;
using UnityEngine;

public class LandingPadGenerator
{
    private const int EmptyCollectionCount = 0;

    private readonly LevelObjectCatalog _objectCatalog;
    private readonly LevelTemplatePointCache _pointCache;
    private readonly PlacementPointSelector _pointSelector;
    private readonly RandomElementSelector _prefabSelector;
    private readonly SpawnTransformCalculator _transformCalculator;

    public LandingPadGenerator(LevelObjectCatalog objectCatalog, LevelTemplatePointCache pointCache, PlacementPointSelector pointSelector, RandomElementSelector prefabSelector, SpawnTransformCalculator transformCalculator)
    {
        _objectCatalog = objectCatalog;
        _pointCache = pointCache;
        _pointSelector = pointSelector;
        _prefabSelector = prefabSelector;
        _transformCalculator = transformCalculator;
    }

    public List<LandingPadSpawnData> Generate(LevelGenerationPreparationResult preparationResult)
    {
        LevelTemplate template = preparationResult.Template;
        int landingPadCount = preparationResult.Parameters.ShipCount;

        List<Transform> selectedPoints = _pointSelector.SelectPoints(_pointCache.GetPoints(template).LandingPadPoints, landingPadCount);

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
            Vector3 position = _transformCalculator.CalculateLocalPosition(template.transform, point.position);
            Quaternion rotation = _transformCalculator.CalculateLocalRotation(template.transform, prefab.transform.rotation);

            spawnData.Add(new LandingPadSpawnData(prefab, position, rotation));
        }

        return spawnData;
    }
}
