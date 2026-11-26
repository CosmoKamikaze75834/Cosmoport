using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ShipRoutePresenter : MonoBehaviour
{
    private RouteDrawingSession _routeDrawingSession;
    private ShipRouteRegistry _routeRegistry;

    private void OnDestroy()
    {
        if (_routeDrawingSession != null)
            _routeDrawingSession.RouteCompleted -= OnRouteCompleted;

        if (_routeRegistry == null)
            return;

        foreach (ShipMovement shipMovement in _routeRegistry.RegisteredShips)
        {
            if (shipMovement != null)
                Unsubscribe(shipMovement);
        }

        _routeRegistry.Clear();
    }

    private void OnRouteCompleted(Ship ship, IReadOnlyList<Vector3> route)
    {
        ShipMovement shipMovement = ship.ShipMovement;

        if (_routeRegistry.TryGetRenderer(shipMovement, out _))
            Unsubscribe(shipMovement);

        RouteRenderer routeRenderer = _routeRegistry.CreateOrReplace(shipMovement);

        routeRenderer.ShowRoute(route);

        Subscribe(shipMovement);
    }

    private void OnMovementEnded(ShipMovement shipMovement)
    {
        Unsubscribe(shipMovement);

        _routeRegistry.Remove(shipMovement);
    }

    private void OnRouteProgressed(ShipMovement shipMovement, Vector3 position, int targetPointIndex)
    {
        if (!_routeRegistry.TryGetRenderer(shipMovement, out RouteRenderer routeRenderer))
            return;

        routeRenderer.UpdateProgress(position, targetPointIndex);
    }

    private void Subscribe(ShipMovement shipMovement)
    {
        shipMovement.RouteProgressed += OnRouteProgressed;
        shipMovement.MovementCompleted += OnMovementEnded;
        shipMovement.MovementStopped += OnMovementEnded;
    }

    private void Unsubscribe(ShipMovement shipMovement)
    {
        shipMovement.RouteProgressed -= OnRouteProgressed;
        shipMovement.MovementCompleted -= OnMovementEnded;
        shipMovement.MovementStopped -= OnMovementEnded;
    }

    [Inject]
    private void Construct(RouteDrawingSession routeDrawingSession, ShipRouteRegistry routeRegistry)
    {
        _routeDrawingSession = routeDrawingSession;
        _routeRegistry = routeRegistry;

        _routeDrawingSession.RouteCompleted += OnRouteCompleted;
    }
}