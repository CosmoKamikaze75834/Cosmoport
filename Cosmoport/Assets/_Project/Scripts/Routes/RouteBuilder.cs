using System;
using System.Collections.Generic;
using UnityEngine;

//’ранит последовательность мировых точек, добавл€ет новые точки, очищает и предоставл€ет сформированный маршрут.
public class RouteBuilder
{
    private const float MinPointDistance = 0.1f;

    private readonly List<Vector3> _waypoints = new List<Vector3>();

    public int PointCount => _waypoints.Count;

    public event Action<Vector3> PointAdded;
    public event Action RouteCleared;

    public void AddPoint(Vector3 worldPosition)
    {
        if(TryGetLastPoint(out Vector3 lastPoint))//есть последн€€ точка
        {
            float distance = Vector3.Distance(lastPoint, worldPosition);

            if(distance < MinPointDistance)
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
        if (_waypoints.Count == 0)
        {
            lastPoint = Vector3.zero;
            return false;
        }

        lastPoint = _waypoints[_waypoints.Count - 1];
        return true;
    }
}