using System;
using UnityEngine;

public class SphereCastChecker : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;

    public RaycastHit[] GetHits(Vector3 startPoint, Vector3 endPoint, float radius, out Vector3 direction)
    {
        if (TryCalculateSegment(startPoint, endPoint, out direction, out float distance) == false)
            return Array.Empty<RaycastHit>();

        return Physics.SphereCastAll(startPoint, radius, direction, distance, _layerMask, QueryTriggerInteraction.Ignore);
    }

    private bool TryCalculateSegment(Vector3 startPoint, Vector3 endPoint, out Vector3 direction, out float distance)
    {
        Vector3 displacement = endPoint - startPoint;

        direction = displacement.normalized;
        distance = displacement.magnitude;

        return distance > Mathf.Epsilon;
    }
}