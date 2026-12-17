using UnityEngine;

public class ShipObstacleOverlapValidator : IObjectOverlapValidator
{
    private readonly ShipObstacleDistanceCalculator _distanceCalculator;
    private readonly ObjectPairChecker _objectPairChecker;
    private readonly CircleBoxDistanceCalculator _boxDistanceCalculator;

    public ShipObstacleOverlapValidator(ShipObstacleDistanceCalculator distanceCalculator, ObjectPairChecker objectPairChecker, CircleBoxDistanceCalculator boxDistanceCalculator)
    {
        _distanceCalculator = distanceCalculator;
        _objectPairChecker = objectPairChecker;
        _boxDistanceCalculator = boxDistanceCalculator;
    }

    public bool Validate(LevelGenerationContext context)
    {
        return _objectPairChecker.HasMatchingPair(context.Ships, context.Obstacles, (ship, obstacle) => HasOverlap(context.Template, ship, obstacle)) == false;
    }

    private bool HasOverlap(LevelTemplate template, ShipSpawnData ship, ObstacleSpawnData obstacle)
    {
        Vector3 offset = _distanceCalculator.CalculateOffset(template, ship, obstacle);
        float radius = ship.Prefab.CollisionArea.Radius;

        return _boxDistanceCalculator.HasOverlap(offset, radius);
    }
}