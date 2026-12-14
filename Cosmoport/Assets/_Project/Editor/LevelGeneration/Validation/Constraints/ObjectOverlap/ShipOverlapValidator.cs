using UnityEngine;

public class ShipOverlapValidator: IObjectOverlapValidator
{
    private readonly ShipCollisionCenterCalculator _centerCalculator;
    private readonly ObjectPairOverlapChecker _pairOverlapChecker;

    public ShipOverlapValidator(ShipCollisionCenterCalculator centerCalculator, ObjectPairOverlapChecker pairOverlapChecker)
    {
        _centerCalculator = centerCalculator;
        _pairOverlapChecker = pairOverlapChecker;
    }

    public bool Validate(LevelGenerationContext context)
    {
        return _pairOverlapChecker.HasOverlap(context.Ships, (first, second) => 
        HasOverlap(context.Template, first, second)) == false;
    }

    private bool HasOverlap(LevelTemplate template, ShipSpawnData firstShip, ShipSpawnData secondShip)
    {
        Vector3 firstCenter = _centerCalculator.Calculate(template, firstShip);
        Vector3 secondCenter = _centerCalculator.Calculate(template, secondShip);

        float firstRadius = firstShip.Prefab.CollisionArea.Radius;
        float secondRadius = secondShip.Prefab.CollisionArea.Radius;

        Vector3 centerOffset = secondCenter - firstCenter;
        Vector2 planarOffset = new Vector2(centerOffset.x, centerOffset.z);

        float totalRadius = firstRadius + secondRadius;

        return planarOffset.sqrMagnitude <= totalRadius * totalRadius;
    }
}