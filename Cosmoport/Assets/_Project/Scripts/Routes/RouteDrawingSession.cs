using System;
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

    private ShipInteractionArea _currentAreaShip;

    public RouteDrawingSession(IRouteInput routeInput, ShipDetector shipDetector, RouteBuilder routeBuilder, ScreenToWorldConverter screenToWorldConverter)
    {
        _routeInput = routeInput;
        _shipDetector = shipDetector;
        _routeBuilder = routeBuilder;
        _screenToWorldConverter = screenToWorldConverter;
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
        _currentAreaShip = _shipDetector.Detect(screenCoordinates);

        if (_currentAreaShip == null)
            return;

        _routeBuilder.Clear();
        _routeBuilder.AddPoint(_currentAreaShip.Center);
    }

    private void ContinueDrawing(Vector2 screenCoordinates)
    {
        if (_currentAreaShip == null)
            return;

        //worldPosition - новая позиция указателя
        if (_screenToWorldConverter.TryGetWorldPosition(screenCoordinates, out Vector3 worldPosition))
            _routeBuilder.AddPoint(worldPosition);
    }

    private void FinishDrawing()
    {
        if (_currentAreaShip == null)
            return;

        if (_routeBuilder.PointCount < MinCountPoints)
        {
            CompleteSession();
            return;
        }

        var route = _routeBuilder.CopyRoute();

        CompleteSession();
    }

    private void CompleteSession()
    {
        _routeBuilder.Clear();
        _currentAreaShip = null;
    }
}