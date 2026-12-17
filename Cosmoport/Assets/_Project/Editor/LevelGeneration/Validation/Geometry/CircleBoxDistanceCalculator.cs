using UnityEngine;

public class CircleBoxDistanceCalculator
{
    private const float MinDistance = 0f;

    public float Calculate(Vector3 circleCenter, float radius, BoxColliderGeometry boxGeometry)
    {
        Vector3 offset = CalculateOffset(circleCenter, boxGeometry);

        return Calculate(offset, radius);
    }

    public float Calculate(Vector3 offset, float radius)
    {
        float distance = offset.magnitude;
        float gap = distance - radius;

        return Mathf.Max(MinDistance, gap);
    }

    public Vector3 CalculateOffset(Vector3 circleCenter, BoxColliderGeometry boxGeometry)
    {
        Vector3 planarCenter = new Vector3(circleCenter.x, boxGeometry.Center.y, circleCenter.z);
        Vector3 localCenter = Quaternion.Inverse(boxGeometry.Rotation) * (planarCenter - boxGeometry.Center);

        Vector3 halfSize = boxGeometry.HalfSize;

        Vector3 closestPoint = new Vector3(Mathf.Clamp(localCenter.x, -halfSize.x, halfSize.x), Mathf.Clamp(localCenter.y, -halfSize.y, halfSize.y), Mathf.Clamp(localCenter.z, -halfSize.z, halfSize.z));

        return localCenter - closestPoint;
    }

    public bool HasOverlap(Vector3 offset, float radius)
    {
        float squaredDistance = offset.sqrMagnitude;
        float squaredRadius = radius * radius;

        return squaredDistance <= squaredRadius;
    }
}