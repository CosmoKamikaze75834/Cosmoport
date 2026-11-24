using System.Collections.Generic;
using UnityEngine;

public class RouteProcessor
{
    private readonly RouteSmoother _routeSmoother;
    private readonly RouteValidator _routeValidator;

    public RouteProcessor(RouteSmoother routeSmoother, RouteValidator routeValidator)
    {
        _routeSmoother = routeSmoother;
        _routeValidator = routeValidator;
    }

    public IReadOnlyList<Vector3> Process(IReadOnlyList<Vector3> route, Ship ship)
    {
        IReadOnlyList<Vector3> smoothedRoute = _routeSmoother.Smooth(route);

        bool isSmoothedRouteValid = _routeValidator.IsRouteValid(smoothedRoute, ship);

        return isSmoothedRouteValid ? smoothedRoute : route;
    }
}