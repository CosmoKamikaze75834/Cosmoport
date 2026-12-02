using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class RouteDrawingSession : IInitializable, IDisposable
{
    private const int MinCountPoints = 2;

    private readonly IRouteInput _routeInput;

    private readonly ShipDetector _shipDetector;
    private readonly RouteBuilder _routeBuilder;
    private readonly ScreenToWorldConverter _screenToWorldConverter;
    private readonly RouteValidator _routeValidator;
    private readonly RouteProcessor _routeProcessor;
    private readonly GameplayInputBlocker _inputBlocker;

    private Ship _currentShip;

    public event Action<Ship, IReadOnlyList<Vector3>> RouteCompleted;

    public RouteDrawingSession(IRouteInput routeInput, ShipDetector shipDetector, RouteBuilder routeBuilder,
        ScreenToWorldConverter screenToWorldConverter, RouteValidator routeValidator, RouteProcessor routeProcessor, GameplayInputBlocker inputBlocker)
    {
        _routeInput = routeInput;
        _shipDetector = shipDetector;
        _routeBuilder = routeBuilder;
        _screenToWorldConverter = screenToWorldConverter;
        _routeValidator = routeValidator;
        _routeProcessor = routeProcessor;
        _inputBlocker = inputBlocker;
    }

    public void Initialize()
    {
        _routeInput.PointerPressed += StartDrawing;
        _routeInput.PointerMoved += ContinueDrawing;
        _routeInput.PointerReleased += FinishDrawing;
        _inputBlocker.InputBlocked += CompleteSession;
    }

    public void Dispose()
    {
        _routeInput.PointerPressed -= StartDrawing;
        _routeInput.PointerMoved -= ContinueDrawing;
        _routeInput.PointerReleased -= FinishDrawing;
        _inputBlocker.InputBlocked -= CompleteSession;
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
        if (_currentShip == null)
            return;

        if (!_screenToWorldConverter.TryGetWorldPosition(screenCoordinates, out Vector3 worldPosition))
            return;

        if (!_routeBuilder.TryGetLastPoint(out Vector3 lastPoint))
            return;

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
        IReadOnlyList<Vector3> movementRoute = _routeProcessor.Process(route, _currentShip);

        _currentShip.ShipMovement.SetRoute(movementRoute);

        RouteCompleted?.Invoke(_currentShip, movementRoute);

        CompleteSession();
    }

    private void CompleteSession()
    {
        _routeBuilder.Clear();
        _currentShip = null;
    }
}