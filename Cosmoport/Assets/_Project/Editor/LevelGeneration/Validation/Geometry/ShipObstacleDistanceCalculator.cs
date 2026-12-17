using UnityEngine;

public class ShipObstacleDistanceCalculator
{
    private readonly ShipCollisionCenterCalculator _centerCalculator;
    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;
    private readonly CircleBoxDistanceCalculator _circleBoxDistanceCalculator;

    public ShipObstacleDistanceCalculator(ShipCollisionCenterCalculator centerCalculator, 
        BoxColliderGeometryCalculator boxGeometryCalculator, CircleBoxDistanceCalculator circleBoxDistanceCalculator)
    {
        _centerCalculator = centerCalculator;
        _boxGeometryCalculator = boxGeometryCalculator;
        _circleBoxDistanceCalculator = circleBoxDistanceCalculator;
    }

    public float Calculate(LevelTemplate template, ShipSpawnData ship, ObstacleSpawnData obstacle)
    {
        Vector3 offset = CalculateOffset(template, ship, obstacle);
        float radius = ship.Prefab.CollisionArea.Radius;

        return _circleBoxDistanceCalculator.Calculate(offset, radius);
    }

    public Vector3 CalculateOffset(LevelTemplate template, ShipSpawnData ship, ObstacleSpawnData obstacle)
    {
        Vector3 shipCenter = _centerCalculator.Calculate(template, ship);

        BoxColliderGeometry obstacleGeometry = _boxGeometryCalculator.Calculate(template, obstacle.Prefab.Collider, obstacle.Prefab.transform, obstacle.Position, obstacle.Rotation);

        return _circleBoxDistanceCalculator.CalculateOffset(shipCenter, obstacleGeometry);
    }
}