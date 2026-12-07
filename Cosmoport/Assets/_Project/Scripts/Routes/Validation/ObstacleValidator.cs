using UnityEngine;
using Zenject;

public class ObstacleValidator : IRouteConstraint
{
    private readonly SphereCastChecker _castChecker;
    private readonly ShipSeparationChecker _separationChecker;

    public ObstacleValidator(SphereCastChecker castChecker, ShipSeparationChecker separationChecker)
    {
        _castChecker = castChecker;
        _separationChecker = separationChecker;
    }

    public bool IsValid(Vector3 lastPointRoute, Vector3 newPoint, Ship selectedShip)
    {
        RaycastHit[] hits = _castChecker.GetHits(lastPointRoute, newPoint, selectedShip.CollisionArea.Radius, out Vector3 direction);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(selectedShip.transform))
                continue;

            if (_separationChecker.CanMoveAwayFromShip(hit, lastPointRoute, direction))
                continue;

            return false;
        }

        return true;
    }
}