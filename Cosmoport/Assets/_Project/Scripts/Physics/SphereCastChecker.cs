using UnityEngine;

public class SphereCastChecker : MonoBehaviour
{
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
}