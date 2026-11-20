using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RouteRenderer : MonoBehaviour
{
    private const int EmptyPositionCount = 0;
    private const int LastIndexOffset = 1;

    [SerializeField] private float VerticalOffset = 1f;

    private LineRenderer _lineRenderer;

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }

    public void ShowRoute(IReadOnlyList<Vector3> waypoints)
    {
        _lineRenderer.positionCount = waypoints.Count;

        for (int i = 0; i < waypoints.Count; i++)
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

    private Vector3 ApplyVerticalOffset(Vector3 position)
    {
        return position + Vector3.up * VerticalOffset;
    }
}