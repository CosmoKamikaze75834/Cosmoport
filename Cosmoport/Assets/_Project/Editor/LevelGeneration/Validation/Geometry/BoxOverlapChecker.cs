using UnityEngine;

public class BoxOverlapChecker
{
    private const float OverlapTolerance = 0.00001f;

    public bool HasOverlap(BoxColliderGeometry first, BoxColliderGeometry second)
    {
        if (HasSeparatingAxis(first, second, first.Rotation))
            return false;

        if (HasSeparatingAxis(first, second, second.Rotation))
            return false;

        return true;
    }

    private bool HasSeparatingAxis(BoxColliderGeometry first, BoxColliderGeometry second, Quaternion rotation)
    {
        Vector3 rightAxis = Vector3.Cross(Vector3.up, rotation * Vector3.right);
        Vector3 upAxis = Vector3.Cross(Vector3.up, rotation * Vector3.up);
        Vector3 forwardAxis = Vector3.Cross(Vector3.up, rotation * Vector3.forward);

        return IsSeparated(first, second, rightAxis) ||
               IsSeparated(first, second, upAxis) ||
               IsSeparated(first, second, forwardAxis);
    }

    private bool IsSeparated(BoxColliderGeometry first, BoxColliderGeometry second, Vector3 axis)
    {
        Vector3 centerOffset = second.Center - first.Center;

        float distance = Mathf.Abs(Vector3.Dot(centerOffset, axis));

        float firstRadius = CalculateProjectionRadius(first, axis);
        float secondRadius = CalculateProjectionRadius(second, axis);

        float tolerance = OverlapTolerance * axis.magnitude;

        return distance > firstRadius + secondRadius + tolerance;
    }

    private float CalculateProjectionRadius(BoxColliderGeometry geometry, Vector3 axis)
    {
        Vector3 right = geometry.Rotation * Vector3.right;
        Vector3 up = geometry.Rotation * Vector3.up;
        Vector3 forward = geometry.Rotation * Vector3.forward;

        float rightProjection = Mathf.Abs(Vector3.Dot(right, axis)) * geometry.HalfSize.x;
        float upProjection = Mathf.Abs(Vector3.Dot(up, axis)) * geometry.HalfSize.y;
        float forwardProjection = Mathf.Abs(Vector3.Dot(forward, axis)) * geometry.HalfSize.z;

        return rightProjection + upProjection + forwardProjection;
    }
}