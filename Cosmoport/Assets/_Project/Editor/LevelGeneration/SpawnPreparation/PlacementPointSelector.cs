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
        if (availablePoints == null)
            throw new ArgumentNullException(nameof(availablePoints));

        if (availablePoints.Count == MinPointCount)
            return null;

        return _randomElementSelector.Select(availablePoints);
    }

    public List<Transform> SelectPoints(IReadOnlyList<Transform> availablePoints, int pointCount)
    {
        ValidateSelectionArguments(availablePoints, pointCount);

        List<Transform> remainingPoints = new List<Transform>(availablePoints);
        List<Transform> selectedPoints = new List<Transform>();

        for (int i = 0; i < pointCount; i++)
        {
            Transform selectedPoint = SelectPoint(remainingPoints);

            selectedPoints.Add(selectedPoint);
            remainingPoints.Remove(selectedPoint);
        }

        return selectedPoints;
    }

    private void ValidateSelectionArguments(IReadOnlyList<Transform> availablePoints, int pointCount)
    {
        if (availablePoints == null)
            throw new ArgumentNullException(nameof(availablePoints));

        if (pointCount < 0)
            throw new ArgumentOutOfRangeException(nameof(pointCount));

        if (pointCount > availablePoints.Count)
            throw new InvalidOperationException("Not enough available points.");
    }
}