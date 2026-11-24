using System;
using System.Collections.Generic;
using UnityEngine;

public class RouteBuilder
{
    private const float MinPointDistance = 0.1f;
    private const int EmptyPointCount = 0;
    private const int LastIndexOffset = 1;

    private readonly List<Vector3> _waypoints = new List<Vector3>();

    public int PointCount => _waypoints.Count;

    public event Action<Vector3> PointAdded;
    public event Action RouteCleared;

    public void AddPoint(Vector3 worldPosition)
    {
        if (TryGetLastPoint(out Vector3 lastPoint))
        {
            float distance = Vector3.Distance(lastPoint, worldPosition);

            if (distance < MinPointDistance)
                return;
        }

        _waypoints.Add(worldPosition);
        PointAdded?.Invoke(worldPosition);
    }

    public void Clear()
    {
        _waypoints.Clear();
        RouteCleared?.Invoke();
    }

    public IReadOnlyList<Vector3> CopyRoute()
    {
        return new List<Vector3>(_waypoints);
    }

    public bool TryGetLastPoint(out Vector3 lastPoint)
    {
        if (_waypoints.Count == EmptyPointCount)
        {
            lastPoint = Vector3.zero;
            return false;
        }

        lastPoint = _waypoints[_waypoints.Count - LastIndexOffset];
        return true;
    }
}