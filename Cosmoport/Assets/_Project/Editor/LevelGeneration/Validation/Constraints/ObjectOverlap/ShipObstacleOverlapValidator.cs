using UnityEngine;

public class ShipObstacleOverlapValidator : IObjectOverlapValidator
{
    private readonly ShipCollisionCenterCalculator _centerCalculator;
    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;
    private ObjectPairOverlapChecker _pairOverlapChecker;

    public ShipObstacleOverlapValidator(ShipCollisionCenterCalculator centerCalculator, BoxColliderGeometryCalculator boxGeometryCalculator, 
        ObjectPairOverlapChecker pairOverlapChecker)
    {
        _centerCalculator = centerCalculator;
        _boxGeometryCalculator = boxGeometryCalculator;
        _pairOverlapChecker = pairOverlapChecker;
    }

    public bool Validate(LevelGenerationContext context)
    {
        return _pairOverlapChecker.HasOverlap(context.Ships, context.Obstacles, (ship, obstacle) => 
        HasOverlap(context.Template, ship, obstacle)) == false;
    }

    private bool HasOverlap(LevelTemplate template, ShipSpawnData ship, ObstacleSpawnData obstacle)
    {
        Vector3 shipCenter = _centerCalculator.Calculate(template, ship);
        float shipRadius = ship.Prefab.CollisionArea.Radius;

        BoxColliderGeometry obstacleGeometry = _boxGeometryCalculator.Calculate(template, obstacle.Prefab.Collider, obstacle.Prefab.transform, 
            obstacle.Position, obstacle.Rotation);

        return HasCircleBoxOverlap(shipCenter, shipRadius, obstacleGeometry.Center, obstacleGeometry.Rotation, obstacleGeometry.HalfSize);
    }

    private bool HasCircleBoxOverlap(Vector3 circleCenter, float radius, Vector3 boxCenter, Quaternion boxRotation, Vector3 halfSize)
    {
        Vector3 planarCenter = new Vector3(circleCenter.x, boxCenter.y, circleCenter.z);
        Vector3 localCenter = Quaternion.Inverse(boxRotation) * (planarCenter - boxCenter);

        Vector3 closestPoint = new Vector3(Mathf.Clamp(localCenter.x, -halfSize.x, halfSize.x), Mathf.Clamp(localCenter.y, -halfSize.y, halfSize.y), 
            Mathf.Clamp(localCenter.z, -halfSize.z, halfSize.z));

        float squaredDistance = (localCenter - closestPoint).sqrMagnitude;
        float squaredRadius = radius * radius;

        return squaredDistance <= squaredRadius;
    }
}