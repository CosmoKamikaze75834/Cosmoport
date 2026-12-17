using UnityEngine;

public class BoxDistanceCalculator
{
    private const float MinDistance = 0f;
    private const int MinCornerCoordinate = -1;
    private const int MaxCornerCoordinate = 1;
    private const int CornerStep = 2;

    private readonly BoxOverlapChecker _boxOverlapChecker;
    private readonly CircleBoxDistanceCalculator _circleBoxDistanceCalculator;

    public BoxDistanceCalculator(BoxOverlapChecker boxOverlapChecker, CircleBoxDistanceCalculator circleBoxDistanceCalculator)
    {
        _boxOverlapChecker = boxOverlapChecker;
        _circleBoxDistanceCalculator = circleBoxDistanceCalculator;
    }

    public float Calculate(BoxColliderGeometry first, BoxColliderGeometry second)
    {
        if (_boxOverlapChecker.HasOverlap(first, second))
            return MinDistance;

        float firstSquaredDistance = CalculateMinSquaredDistance(first, second);
        float secondSquaredDistance = CalculateMinSquaredDistance(second, first);

        return Mathf.Sqrt(Mathf.Min(firstSquaredDistance, secondSquaredDistance));
    }

    private float CalculateMinSquaredDistance(BoxColliderGeometry source, BoxColliderGeometry target)
    {
        float minSquaredDistance = float.PositiveInfinity;

        for (int x = MinCornerCoordinate; x <= MaxCornerCoordinate; x += CornerStep)
        {
            for (int y = MinCornerCoordinate; y <= MaxCornerCoordinate; y += CornerStep)
            {
                for (int z = MinCornerCoordinate; z <= MaxCornerCoordinate; z += CornerStep)
                {
                    Vector3 corner = CalculateCorner(source, x, y, z);
                    Vector3 offset = _circleBoxDistanceCalculator.CalculateOffset(corner, target);

                    minSquaredDistance = Mathf.Min(minSquaredDistance, offset.sqrMagnitude);
                }
            }
        }

        return minSquaredDistance;
    }

    private Vector3 CalculateCorner(BoxColliderGeometry geometry, int x, int y, int z)
    {
        Vector3 localCorner = Vector3.Scale(geometry.HalfSize, new Vector3(x, y, z));

        return geometry.Center + geometry.Rotation * localCorner;
    }
}