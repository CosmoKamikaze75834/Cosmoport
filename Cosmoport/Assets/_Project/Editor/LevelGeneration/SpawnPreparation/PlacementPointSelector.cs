using System;
using System.Collections.Generic;
using UnityEngine;

public class PlacementPointSelector
{
    private const int MinPointCount = 0;

    private readonly RandomElementSelector _randomElementSelector;

    public PlacementPointSelector(RandomElementSelector randomElementSelector)
    {
        _randomElementSelector = randomElementSelector;
    }

    public Transform SelectPoint(IReadOnlyList<Transform> availablePoints)
    {
        return _randomElementSelector.Select(availablePoints);
    }

    public List<Transform> SelectPoints(IReadOnlyList<Transform> availablePoints, int pointCount)
    {
        ValidateSelectionArguments(availablePoints, pointCount);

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

    private void ValidateSelectionArguments(IReadOnlyList<Transform> availablePoints, int pointCount)
    {
        if (availablePoints == null)
            throw new ArgumentNullException(nameof(availablePoints));

        if (pointCount < MinPointCount)
            throw new ArgumentOutOfRangeException(nameof(pointCount));

        if (availablePoints.Count < pointCount)
            throw new InvalidOperationException("Not enough placement points.");
    }
}