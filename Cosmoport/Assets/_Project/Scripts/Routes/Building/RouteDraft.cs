using System.Collections.Generic;
using UnityEngine;

public class RouteDraft
{
    private readonly RouteBuilder _routeBuilder;
    private readonly ScreenToWorldConverter _screenToWorldConverter;
    private readonly RouteValidator _routeValidator;

    public int PointCount => _routeBuilder.PointCount;

    public RouteDraft(RouteBuilder routeBuilder, ScreenToWorldConverter screenToWorldConverter, RouteValidator routeValidator)
    {
        _routeBuilder = routeBuilder;
        _screenToWorldConverter = screenToWorldConverter;
        _routeValidator = routeValidator;
    }

    public void Start(Vector3 startPoint)
    {
        _routeBuilder.Clear();
        _routeBuilder.AddPoint(startPoint);
    }

    public void AddPoint(Vector2 screenCoordinates, Ship ship)
    {
        if (!_screenToWorldConverter.TryGetWorldPosition(screenCoordinates, out Vector3 worldPosition))
            return;

        if (!_routeBuilder.TryGetLastPoint(out Vector3 lastPoint))
            return;

        if (!_routeValidator.IsValid(lastPoint, worldPosition, ship))
            return;

        _routeBuilder.AddPoint(worldPosition);
    }

    public IReadOnlyList<Vector3> CopyRoute()
    {
        return _routeBuilder.CopyRoute();
    }

    public void Clear()
    {
        _routeBuilder.Clear();
    }
}