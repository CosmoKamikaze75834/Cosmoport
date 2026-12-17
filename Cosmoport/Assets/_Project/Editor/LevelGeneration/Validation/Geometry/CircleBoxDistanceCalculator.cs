using UnityEngine;

public class CircleBoxDistanceCalculator
{
    private const float MinDistance = 0f;
    private const float MinSegmentLength = 0f;
    private const float MinSegmentFactor = 0f;
    private const float MaxSegmentFactor = 1f;
    private const float OverlapTolerance = 0.00001f;

    private const int MinSign = -1;
    private const int MaxSign = 1;
    private const int SignStep = 2;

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
        Vector2 centerOffset = ProjectToPlane(circleCenter - boxGeometry.Center);

        Vector2 right = ProjectToPlane(boxGeometry.Rotation * Vector3.right * boxGeometry.HalfSize.x);
        Vector2 up = ProjectToPlane(boxGeometry.Rotation * Vector3.up * boxGeometry.HalfSize.y);
        Vector2 forward = ProjectToPlane(boxGeometry.Rotation * Vector3.forward * boxGeometry.HalfSize.z);

        if (IsInside(centerOffset, right, up, forward))
            return Vector3.zero;

        Vector2 closestOffset = CalculateClosestOffset(centerOffset, right, up, forward);

        return new Vector3(closestOffset.x, 0f, closestOffset.y);
    }

    public bool HasOverlap(Vector3 offset, float radius)
    {
        float squaredDistance = offset.sqrMagnitude;

        float radiusWithTolerance = radius + OverlapTolerance;
        float squaredRadius = radiusWithTolerance * radiusWithTolerance;

        return squaredDistance <= squaredRadius;
    }

    private Vector2 ProjectToPlane(Vector3 point)
    {
        return new Vector2(point.x, point.z);
    }

    private bool IsInside(Vector2 point, Vector2 right, Vector2 up, Vector2 forward)
    {
        return IsSeparated(point, right, right, up, forward) == false &&
               IsSeparated(point, up, right, up, forward) == false &&
               IsSeparated(point, forward, right, up, forward) == false;
    }

    private bool IsSeparated(Vector2 point, Vector2 edge, Vector2 right, Vector2 up, Vector2 forward)
    {
        Vector2 axis = new Vector2(-edge.y, edge.x);

        float distance = Mathf.Abs(Vector2.Dot(point, axis));

        float projectionRadius = Mathf.Abs(Vector2.Dot(right, axis)) +
                                 Mathf.Abs(Vector2.Dot(up, axis)) +
                                 Mathf.Abs(Vector2.Dot(forward, axis));

        return distance > projectionRadius;
    }

    private Vector2 CalculateClosestOffset(Vector2 point, Vector2 right, Vector2 up, Vector2 forward)
    {
        Vector2 closestOffset = point;

        CheckEdges(point, right, up, forward, ref closestOffset);
        CheckEdges(point, up, right, forward, ref closestOffset);
        CheckEdges(point, forward, right, up, ref closestOffset);

        return closestOffset;
    }

    private void CheckEdges(Vector2 point, Vector2 edge, Vector2 firstSide, Vector2 secondSide, ref Vector2 closestOffset)
    {
        for (int firstSign = MinSign; firstSign <= MaxSign; firstSign += SignStep)
        {
            for (int secondSign = MinSign; secondSign <= MaxSign; secondSign += SignStep)
            {
                Vector2 edgeCenter = firstSide * firstSign + secondSide * secondSign;

                Vector2 start = edgeCenter - edge;
                Vector2 end = edgeCenter + edge;

                Vector2 offset = CalculateSegmentOffset(point, start, end);

                if (offset.sqrMagnitude < closestOffset.sqrMagnitude)
                    closestOffset = offset;
            }
        }
    }

    private Vector2 CalculateSegmentOffset(Vector2 point, Vector2 start, Vector2 end)
    {
        Vector2 segment = end - start;

        float squaredLength = segment.sqrMagnitude;

        if (squaredLength <= MinSegmentLength)
            return point - start;

        float factor = Vector2.Dot(point - start, segment) / squaredLength;

        factor = Mathf.Clamp(factor, MinSegmentFactor, MaxSegmentFactor);

        Vector2 closestPoint = start + segment * factor;

        return point - closestPoint;
    }
}