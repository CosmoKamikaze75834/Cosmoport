using UnityEngine;

public class ShipSpawnConstraint : ILevelGenerationConstraint
{
    private readonly ObjectPairChecker _objectPairChecker;
    private readonly ShipCollisionCenterCalculator _centerCalculator;
    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;
    private readonly CircleBoxDistanceCalculator _circleBoxDistanceCalculator;

    public ShipSpawnConstraint(ObjectPairChecker objectPairChecker, ShipCollisionCenterCalculator centerCalculator, 
        BoxColliderGeometryCalculator boxGeometryCalculator, CircleBoxDistanceCalculator circleBoxDistanceCalculator)
    {
        _objectPairChecker = objectPairChecker;
        _centerCalculator = centerCalculator;
        _boxGeometryCalculator = boxGeometryCalculator;
        _circleBoxDistanceCalculator = circleBoxDistanceCalculator;
    }

    public bool Validate(LevelGenerationContext context)
    {
        return _objectPairChecker.HasMatchingPair(context.Ships, context.LandingPads, (ship, landingPad) => 
        HasInvalidPlacement(context.Template, ship, landingPad)) == false;
    }

    private bool HasInvalidPlacement(LevelTemplate template, ShipSpawnData ship, LandingPadSpawnData landingPad)
    {
        if(ship.Prefab.ShipType != landingPad.Prefab.ShipType)
            return false;

        Vector3 shipCenter = _centerCalculator.Calculate(template, ship);
        float shipRadius = ship.Prefab.CollisionArea.Radius;

        if (_boxGeometryCalculator.TryCalculateLandingPadGeometry(template, landingPad, out BoxColliderGeometry landingPadGeometry) == false)
            return true;

        Vector3 offset = _circleBoxDistanceCalculator.CalculateOffset(shipCenter, landingPadGeometry);

        return _circleBoxDistanceCalculator.HasOverlap(offset, shipRadius);
    }
}