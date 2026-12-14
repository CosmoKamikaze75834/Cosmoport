using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LandingPadObstacleOverlapValidator : IObjectOverlapValidator
{
    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;
    private readonly BoxOverlapChecker _boxOverlapChecker;
    private readonly ObjectPairOverlapChecker _pairOverlapChecker;

    public LandingPadObstacleOverlapValidator(BoxColliderGeometryCalculator boxGeometryCalculator, BoxOverlapChecker boxOverlapChecker, ObjectPairOverlapChecker pairOverlapChecker)
    {
        _boxGeometryCalculator = boxGeometryCalculator;
        _boxOverlapChecker = boxOverlapChecker;
        _pairOverlapChecker = pairOverlapChecker;
    }

    public bool Validate(LevelGenerationContext context)
    {
        List<BoxColliderGeometry> landingPadGeometries = new List<BoxColliderGeometry>();
        List<BoxColliderGeometry> obstacleGeometries = new List<BoxColliderGeometry>();

        foreach (LandingPadSpawnData landingPad in context.LandingPads)
        {
            if (TryCalculateLandingPadGeometry(context.Template, landingPad, out BoxColliderGeometry geometry) == false)
                return false;

            landingPadGeometries.Add(geometry);
        }

        foreach (ObstacleSpawnData obstacle in context.Obstacles)
        {
            BoxColliderGeometry geometry = _boxGeometryCalculator.Calculate(context.Template, obstacle.Prefab.Collider, obstacle.Prefab.transform, obstacle.Position, obstacle.Rotation);

            obstacleGeometries.Add(geometry);
        }

        return _pairOverlapChecker.HasOverlap(landingPadGeometries, obstacleGeometries, _boxOverlapChecker.HasOverlap) == false;
    }

    private bool TryCalculateLandingPadGeometry(LevelTemplate template, LandingPadSpawnData landingPad, out BoxColliderGeometry geometry)
    {
        geometry = null;

        if (landingPad.Prefab.LandingArea.TryGetComponent(out BoxCollider collider) == false)
            return false;

        Transform prefabTransform = landingPad.Prefab.transform;
        Quaternion rotation = Quaternion.Inverse(template.transform.rotation) * prefabTransform.rotation;

        geometry = _boxGeometryCalculator.Calculate(template, collider, prefabTransform, landingPad.Position, rotation);

        return true;
    }
}