using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class RoutePresenter : MonoBehaviour
{
    private const int InitialPointCount = 1;

    [SerializeField] private RouteRenderer _routeRenderer;

    private RouteBuilder _routeBuilder;
    private RouteDrawingSession _routeDrawingSession;

    private void OnEnable()
    {
        _routeBuilder.PointAdded += OnPointAdded;
        _routeDrawingSession.RouteCompleted += OnRouteCompleted;
    }

    private void OnDisable()
    {
        _routeBuilder.PointAdded -= OnPointAdded;
        _routeDrawingSession.RouteCompleted -= OnRouteCompleted;
    }

    private void OnPointAdded(Vector3 position)
    {
        if (_routeBuilder.PointCount == InitialPointCount)
            _routeRenderer.ClearRoute();

        _routeRenderer.AddPoint(position);
    }

    private void OnRouteCompleted(Ship ship, IReadOnlyList<Vector3> route)
    {
        _routeRenderer.ClearRoute();
    }

    [Inject]
    private void Construct(RouteBuilder routeBuilder, RouteDrawingSession routeDrawingSession)
    {
        _routeBuilder = routeBuilder;
        _routeDrawingSession = routeDrawingSession;
    }
}