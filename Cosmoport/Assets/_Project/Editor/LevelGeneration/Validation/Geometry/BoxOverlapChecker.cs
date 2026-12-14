using UnityEngine;

public class BoxOverlapChecker
{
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

        return IsSeparated(first, second, rightAxis) || IsSeparated(first, second, upAxis) || IsSeparated(first, second, forwardAxis);
    }

    private bool IsSeparated(BoxColliderGeometry first, BoxColliderGeometry second, Vector3 axis)
    {
        Vector3 centerOffset = second.Center - first.Center;

        float distance = Mathf.Abs(Vector3.Dot(centerOffset, axis));
        float firstRadius = CalculateProjectionRadius(first, axis);
        float secondRadius = CalculateProjectionRadius(second, axis);

        return distance > firstRadius + secondRadius;
    }

    private float CalculateProjectionRadius(BoxColliderGeometry box, Vector3 axis)
    {
        float x = Mathf.Abs(Vector3.Dot(box.Rotation * Vector3.right, axis)) * box.HalfSize.x;
        float y = Mathf.Abs(Vector3.Dot(box.Rotation * Vector3.up, axis)) * box.HalfSize.y;
        float z = Mathf.Abs(Vector3.Dot(box.Rotation * Vector3.forward, axis)) * box.HalfSize.z;

        return x + y + z;
    }
}