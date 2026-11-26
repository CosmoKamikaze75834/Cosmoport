using UnityEngine;

public class SphereCastChecker : MonoBehaviour
{
    private const float MinSeparationDot = 0f;

    [SerializeField] private LayerMask _layerMask;

    public bool HasHit(Vector3 startPoint, Vector3 endPoint, float radius, Transform ignoredTransform)
    {
        if (!TryCalculateSegment(startPoint, endPoint, out Vector3 direction, out float distance))
            return false;

        RaycastHit[] hits = Physics.SphereCastAll(startPoint, radius, direction, distance, _layerMask, QueryTriggerInteraction.Ignore);

        foreach (var hit in hits)
        {
            if (hit.collider.transform.IsChildOf(ignoredTransform))
                continue;

            if (CanMoveAwayFromShip(hit, startPoint, direction))
                continue;

            return true;
        }

        return false;
    }

    private bool TryCalculateSegment(Vector3 startPoint, Vector3 endPoint, out Vector3 direction, out float distance)
    {
        Vector3 displacement = endPoint - startPoint;

        direction = displacement.normalized;
        distance = displacement.magnitude;

        return distance > Mathf.Epsilon;
    }

    private bool CanMoveAwayFromShip(RaycastHit hit, Vector3 startPoint, Vector3 direction)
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