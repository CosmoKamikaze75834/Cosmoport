using UnityEngine;

public class ShipBoundsValidator : ILevelBoundsValidator
{
    private const int FirstIndex = 0;
    private const int CirclePointCount = 16;
    private const float FullCircleAngle = 360f;

    private readonly ShipCollisionCenterCalculator _centerCalculator;

    public ShipBoundsValidator(ShipCollisionCenterCalculator centerCalculator)
    {
        _centerCalculator = centerCalculator;
    }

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
        Vector3 center = _centerCalculator.Calculate(template, ship);
        float radius = ship.Prefab.CollisionArea.Radius;

        return ValidateCircle(template.MapBounds, center, radius);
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