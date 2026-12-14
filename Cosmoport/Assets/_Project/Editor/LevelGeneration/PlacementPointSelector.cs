using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementPointSelector
{
    private const int FirstIndex = 0;
    private const int EmptyCount = 0;
    private const int MinPointCount = 0;

    public Transform SelectPoint(IReadOnlyList<Transform> availablePoints)
    {
        if (availablePoints.Count == EmptyCount)
            return null;

        int randomIndex = UnityEngine.Random.Range(FirstIndex, availablePoints.Count);

        return availablePoints[randomIndex];
    }

    public List<Transform> SelectPoints(IReadOnlyList<Transform> availablePoints, int pointCount)
    {
        if (pointCount < MinPointCount)
            throw new ArgumentOutOfRangeException(nameof(pointCount));

        if (availablePoints.Count < pointCount)
            throw new InvalidOperationException("Not enough placement points.");

        List<Transform> remainingPoints = new List<Transform>(availablePoints);
        List<Transform> selectedPoints = new List<Transform>();

        while (selectedPoints.Count < pointCount)
        {
            Transform point = SelectPoint(remainingPoints);

            selectedPoints.Add(point);
            remainingPoints.Remove(point);
        }

        return selectedPoints;
    }
}
