using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

//получает информацию о движении космолёта и вызывает соответствующие методы RouteRenderer.
public class ShipRoutePresenter : MonoBehaviour
{
    private RouteDrawingSession _routeDrawingSession;
    private ShipRouteLineFactory _routeLineFactory;

    //космолёт и его линия
    private readonly Dictionary<ShipMovement, RouteRenderer> _routeRenderers = new Dictionary<ShipMovement, RouteRenderer>();

    private void OnDestroy()
    {
        if (_routeDrawingSession != null)
            _routeDrawingSession.RouteCompleted -= OnRouteCompleted;

        foreach (ShipMovement shipMovement in _routeRenderers.Keys)
        {
            if (shipMovement != null)
            {
                shipMovement.RouteProgressed -= OnRouteProgressed;
                shipMovement.MovementCompleted -= OnMovementCompleted;
            }
        }
    }

    private void OnRouteCompleted(Ship ship, IReadOnlyList<Vector3> route)
    {
        ShipMovement shipMovement = ship.ShipMovement;

        //если космолёт уже естьв словаре
        if (_routeRenderers.TryGetValue(shipMovement, out RouteRenderer oldRenderer))
        {
            shipMovement.RouteProgressed -= OnRouteProgressed;
            shipMovement.MovementCompleted -= OnMovementCompleted;
            Destroy(oldRenderer.gameObject);
        }

        RouteRenderer routeRenderer = _routeLineFactory.Create();
        routeRenderer.ShowRoute(route);

        _routeRenderers[shipMovement] = routeRenderer;

        shipMovement.RouteProgressed += OnRouteProgressed;
        shipMovement.MovementCompleted += OnMovementCompleted;
    }

    private void OnMovementCompleted(ShipMovement shipMovement)
    {
        if (!_routeRenderers.TryGetValue(shipMovement, out RouteRenderer routeRenderer))
            return;

        shipMovement.RouteProgressed -= OnRouteProgressed;
        shipMovement.MovementCompleted -= OnMovementCompleted;

        _routeRenderers.Remove(shipMovement);

        Destroy(routeRenderer.gameObject);
    }

    private void OnRouteProgressed(ShipMovement shipMovement, Vector3 position, int targetPointIndex)
    {
        if (!_routeRenderers.TryGetValue(shipMovement, out RouteRenderer routeRenderer))
            return;

        routeRenderer.UpdateProgress(position, targetPointIndex);
    }

    [Inject]
    private void Construct(RouteDrawingSession routeDrawingSession, ShipRouteLineFactory routeLineFactory)
    {
        _routeDrawingSession = routeDrawingSession;
        _routeLineFactory = routeLineFactory;

        _routeDrawingSession.RouteCompleted += OnRouteCompleted;
    }
}