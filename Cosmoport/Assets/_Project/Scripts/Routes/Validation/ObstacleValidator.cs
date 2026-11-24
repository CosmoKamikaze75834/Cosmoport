using UnityEngine;
using Zenject;

public class ObstacleValidator : IRouteConstraint
{
    private readonly SphereCastChecker _castChecker;

    public ObstacleValidator(SphereCastChecker castChecker)
    {
        _castChecker = castChecker;
    }

    public bool IsValid(Vector3 lastPointRoute, Vector3 newPoint, Ship selectedShip)
    {
        return !_castChecker.HasHit(lastPointRoute, newPoint, selectedShip.CollisionArea.Radius, selectedShip.transform);
    }
}