using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class RouteDrawingSession : IInitializable, IDisposable
{
    private const int MinCountPoints = 2;

    private readonly IRouteInput _routeInput;

    private readonly ShipDetector _shipDetector;
    private readonly RouteProcessor _routeProcessor;
    private readonly GameplayInputBlocker _inputBlocker;
    private readonly RouteDraft _routeDraft;

    private Ship _currentShip;

    public event Action<Ship, IReadOnlyList<Vector3>> RouteCompleted;

    public RouteDrawingSession(IRouteInput routeInput, ShipDetector shipDetector, RouteProcessor routeProcessor, 
        GameplayInputBlocker inputBlocker, RouteDraft routeDraft)
    {
        _routeInput = routeInput;
        _shipDetector = shipDetector;
        _routeProcessor = routeProcessor;
        _inputBlocker = inputBlocker;
        _routeDraft = routeDraft;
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

        _routeDraft.Start(_currentShip.InteractionArea.Center);
    }

    private void ContinueDrawing(Vector2 screenCoordinates)
    {
        if (_currentShip == null)
            return;

        _routeDraft.AddPoint(screenCoordinates, _currentShip);
    }

    private void FinishDrawing()
    {
        if (_currentShip == null)
            return;

        if (_routeDraft.PointCount < MinCountPoints)
        {
            CompleteSession();
            return;
        }

        IReadOnlyList<Vector3> route = _routeDraft.CopyRoute();
        IReadOnlyList<Vector3> movementRoute = _routeProcessor.Process(route, _currentShip);

        _currentShip.ShipMovement.SetRoute(movementRoute);

        RouteCompleted?.Invoke(_currentShip, movementRoute);

        CompleteSession();
    }

    private void CompleteSession()
    {
        _routeDraft.Clear();
        _currentShip = null;
    }
}