using UnityEngine;

public class ShipObstacleOverlapValidator : IObjectOverlapValidator
{
    private readonly ShipObstacleDistanceCalculator _distanceCalculator;
    private readonly ObjectPairChecker _objectPairChecker;

    public ShipObstacleOverlapValidator(ShipObstacleDistanceCalculator distanceCalculator, ObjectPairChecker objectPairChecker)
    {
        _distanceCalculator = distanceCalculator;
        _objectPairChecker = objectPairChecker;
    }

    public bool Validate(LevelGenerationContext context)
    {
        return _objectPairChecker.HasMatchingPair(context.Ships, context.Obstacles, (ship, obstacle) => HasOverlap(context.Template, ship, obstacle)) == false;
    }

    private bool HasOverlap(LevelTemplate template, ShipSpawnData ship, ObstacleSpawnData obstacle)
    {
        Vector3 offset = _distanceCalculator.CalculateOffset(template, ship, obstacle);
        float radius = ship.Prefab.CollisionArea.Radius;

        float squaredDistance = offset.sqrMagnitude;
        float squaredRadius = radius * radius;

        return squaredDistance <= squaredRadius;
    }
}