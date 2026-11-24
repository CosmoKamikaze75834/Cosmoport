using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RouteRenderer : MonoBehaviour
{
    private const int EmptyPositionCount = 0;
    private const int FirstPointIndex = 0;
    private const int LastIndexOffset = 1;
    private const int MinTargetPointIndex = 1;
    private const int StartPointCount = 1;

    [SerializeField] private float _verticalOffset = 1f;

    private LineRenderer _lineRenderer;
    private IReadOnlyList<Vector3> _route;

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }

    public void ShowRoute(IReadOnlyList<Vector3> waypoints)
    {
        _route = waypoints;

        _lineRenderer.positionCount = waypoints.Count;

        for (int i = FirstPointIndex; i < waypoints.Count; i++)
            _lineRenderer.SetPosition(i, ApplyVerticalOffset(waypoints[i]));
    }

    public void ClearRoute()
    {
        _lineRenderer.positionCount = EmptyPositionCount;
    }

    public void AddPoint(Vector3 position)
    {
        _lineRenderer.positionCount++;

        _lineRenderer.SetPosition(_lineRenderer.positionCount - LastIndexOffset, ApplyVerticalOffset(position));
    }

    public void UpdateProgress(Vector3 shipPosition, int targetPointIndex)
    {
        if (!IsProgressValid(targetPointIndex))
            return;

        int remainingPoints = _route.Count - targetPointIndex;

        _lineRenderer.positionCount = remainingPoints + StartPointCount;

        Vector3 startPoint = CalculateStartPoint(shipPosition, targetPointIndex);

        _lineRenderer.SetPosition(FirstPointIndex, ApplyVerticalOffset(startPoint));

        UpdateRemainingPoints(targetPointIndex);
    }

    private bool IsProgressValid(int targetPointIndex)
    {
        return _route != null && targetPointIndex >= MinTargetPointIndex && targetPointIndex < _route.Count;
    }

    private Vector3 CalculateStartPoint(Vector3 shipPosition, int targetPointIndex)
    {
        Vector3 startPoint = _route[targetPointIndex];

        startPoint.x = shipPosition.x;
        startPoint.z = shipPosition.z;

        return startPoint;
    }

    private void UpdateRemainingPoints(int targetPointIndex)
    {
        for (int i = targetPointIndex; i < _route.Count; i++)
        {
            int rendererIndex = i - targetPointIndex + StartPointCount;

            _lineRenderer.SetPosition(rendererIndex, ApplyVerticalOffset(_route[i]));
        }
    }

    private Vector3 ApplyVerticalOffset(Vector3 position)
    {
        return position + Vector3.up * _verticalOffset;
    }
}