using UnityEngine;

public class ShipSeparationChecker
{
    private const float MinSeparationDot = 0f;

    public bool CanMoveAwayFromShip(RaycastHit hit, Vector3 startPoint, Vector3 direction)
    {
        if (hit.distance > Mathf.Epsilon)
            return false;

        Ship ship = hit.collider.GetComponentInParent<Ship>();

        if (ship == null)
            return false;

        Vector3 offset = startPoint - ship.transform.position;

        Vector2 awayDirection = new Vector2(offset.x, offset.z);
        Vector2 moveDirection = new Vector2(direction.x, direction.z);

        return Vector2.Dot(awayDirection, moveDirection) > MinSeparationDot;
    }
}