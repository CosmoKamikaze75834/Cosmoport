using UnityEngine;

public class ShipObstacleDistanceCalculator
{
    private const float RotationTolerance = 0.1f;

    private readonly ShipCollisionCenterCalculator _centerCalculator;
    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;
    private readonly CircleBoxDistanceCalculator _circleBoxDistanceCalculator;

    public ShipObstacleDistanceCalculator(ShipCollisionCenterCalculator centerCalculator, BoxColliderGeometryCalculator boxGeometryCalculator, CircleBoxDistanceCalculator circleBoxDistanceCalculator)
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

        Vector3 offset = _circleBoxDistanceCalculator.CalculateOffset(shipCenter, obstacleGeometry);

        LogGeometry(template, ship, obstacle, shipCenter, obstacleGeometry, offset);

        return offset;
    }

    private void LogGeometry(LevelTemplate template, ShipSpawnData ship, ObstacleSpawnData obstacle, Vector3 shipCenter, BoxColliderGeometry geometry, Vector3 offset)
    {
        if (template.name != "MapTemplate_01" || ship.Prefab.name != "BlueShip" || obstacle.Prefab.name != "box2 Variant")
            return;

        Quaternion worldRotation = template.transform.rotation * obstacle.Rotation;

        if (Quaternion.Angle(worldRotation, obstacle.Prefab.transform.rotation) > RotationTolerance)
            return;

        float radius = ship.Prefab.CollisionArea.Radius;
        float distance = offset.magnitude;
        float gap = distance - radius;

        float squaredDistance = offset.sqrMagnitude;
        float squaredRadius = radius * radius;
    }
}