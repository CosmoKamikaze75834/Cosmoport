using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

//управляет одной сессией рисования маршрута
public class RouteDrawingSession : IInitializable, IDisposable
{
    private const int MinCountPoints = 2;

    private readonly IRouteInput _routeInput;
    private readonly ShipDetector _shipDetector;
    private readonly RouteBuilder _routeBuilder;
    private readonly ScreenToWorldConverter _screenToWorldConverter;
    private readonly RouteValidator _routeValidator;
    private readonly RouteSmoother _routeSmoother = new RouteSmoother();

    private Ship _currentShip;

    public RouteDrawingSession(IRouteInput routeInput, ShipDetector shipDetector, RouteBuilder routeBuilder,
        ScreenToWorldConverter screenToWorldConverter, RouteValidator routeValidator)
    {
        _routeInput = routeInput;
        _shipDetector = shipDetector;
        _routeBuilder = routeBuilder;
        _screenToWorldConverter = screenToWorldConverter;
        _routeValidator = routeValidator;
    }

    public void Initialize()
    {
        _routeInput.PointerPressed += StartDrawing;
        _routeInput.PointerMoved += ContinueDrawing;
        _routeInput.PointerReleased += FinishDrawing;
    }

    public void Dispose()
    {
        _routeInput.PointerPressed -= StartDrawing;
        _routeInput.PointerMoved -= ContinueDrawing;
        _routeInput.PointerReleased -= FinishDrawing;
    }

    private void StartDrawing(Vector2 screenCoordinates)
    {
        _currentShip = _shipDetector.Detect(screenCoordinates);

        if (_currentShip == null)
            return;

        _routeBuilder.Clear();
        _routeBuilder.AddPoint(_currentShip.InteractionArea.Center);
    }

    private void ContinueDrawing(Vector2 screenCoordinates)
    {
        //выбран ли космолёт?
        if (_currentShip == null)
            return;

        //переводим экранные координаты в мировые
        if (!_screenToWorldConverter.TryGetWorldPosition(screenCoordinates, out Vector3 worldPosition))
            return;

        //получаем последнию точку
        if (!_routeBuilder.TryGetLastPoint(out Vector3 lastPoint))
            return;

        //проверяем доступен ли маргрут
        if (!_routeValidator.IsValid(lastPoint, worldPosition, _currentShip))
            return;

        _routeBuilder.AddPoint(worldPosition);
    }

    private void FinishDrawing()
    {
        if (_currentShip == null)
            return;

        if (_routeBuilder.PointCount < MinCountPoints)
        {
            CompleteSession();
            return;
        }

        IReadOnlyList<Vector3> route = _routeBuilder.CopyRoute();

        IReadOnlyList<Vector3> smoothedRoute = _routeSmoother.Smooth(route);

        bool isSmoothedRouteValid = _routeValidator.IsRouteValid(smoothedRoute, _currentShip);

        Debug.Log(
            $"Сглаживание: {isSmoothedRouteValid}. " +
            $"Исходных точек: {route.Count}. " +
            $"После сглаживания: {smoothedRoute.Count}");

        IReadOnlyList<Vector3> movementRoute = isSmoothedRouteValid ? smoothedRoute : route;

        _currentShip.ShipMovement.SetRoute(movementRoute);

        CompleteSession();
    }

    private void CompleteSession()
    {
        _routeBuilder.Clear();
        _currentShip = null;
    }
}