using UnityEngine;

public class ShipBoundsValidator : ILevelBoundsValidator
{
    private const int FirstIndex = 0;
    private const int CirclePointCount = 16;
    private const float FullCircleAngle = 360f;

    public bool Validate(LevelGenerationContext context)
    {
        foreach (ShipSpawnData ship in context.Ships)
        {
            if (ValidateShip(context.Template, ship) == false)
                return false;
        }

        return true;
    }

    private bool ValidateShip(LevelTemplate template, ShipSpawnData ship)
    {
        ShipCollisionArea collisionArea = ship.Prefab.CollisionArea;

        Vector3 worldPosition = template.transform.TransformPoint(ship.Position);
        Quaternion worldRotation = template.transform.rotation * ship.Rotation;

        Vector3 centerOffset = collisionArea.transform.position - ship.Prefab.transform.position;
        Quaternion rotationOffset = worldRotation * Quaternion.Inverse(ship.Prefab.transform.rotation);

        Vector3 center = worldPosition + rotationOffset * centerOffset;

        return ValidateCircle(template.MapBounds, center, collisionArea.Radius);
    }

    private bool ValidateCircle(MapBounds mapBounds, Vector3 center, float radius)
    {
        if (mapBounds.Contains(center) == false)
            return false;

        float angleStep = FullCircleAngle / CirclePointCount;

        for (int i = FirstIndex; i < CirclePointCount; i++)
        {
            float angle = i * angleStep;
            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * Vector3.right;
            Vector3 point = center + direction * radius;

            if (mapBounds.Contains(point) == false)
                return false;
        }

        return true;
    }
}