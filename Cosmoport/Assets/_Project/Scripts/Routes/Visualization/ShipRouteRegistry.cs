using System.Collections.Generic;
using UnityEngine;

public class ShipRouteRegistry
{
    private readonly ShipRouteLineFactory _routeLineFactory;

    private readonly Dictionary<ShipMovement, RouteRenderer> _routeRenderers = new Dictionary<ShipMovement, RouteRenderer>();

    public IEnumerable<ShipMovement> RegisteredShips => _routeRenderers.Keys;

    public ShipRouteRegistry(ShipRouteLineFactory routeLineFactory)
    {
        _routeLineFactory = routeLineFactory;
    }

    public RouteRenderer CreateOrReplace(ShipMovement shipMovement)
    {
        Remove(shipMovement);

        RouteRenderer routeRenderer = _routeLineFactory.Create();

        _routeRenderers[shipMovement] = routeRenderer;

        return routeRenderer;
    }

    public bool TryGetRenderer(ShipMovement shipMovement, out RouteRenderer routeRenderer)
    {
        return _routeRenderers.TryGetValue(shipMovement, out routeRenderer);
    }

    public void Remove(ShipMovement shipMovement)
    {
        if (!_routeRenderers.TryGetValue(shipMovement, out RouteRenderer routeRenderer))
            return;

        _routeRenderers.Remove(shipMovement);

        if (routeRenderer != null)
            Object.Destroy(routeRenderer.gameObject);
    }

    public void Clear()
    {
        foreach (RouteRenderer routeRenderer in _routeRenderers.Values)
        {
            if (routeRenderer != null)
                Object.Destroy(routeRenderer.gameObject);
        }

        _routeRenderers.Clear();
    }
}