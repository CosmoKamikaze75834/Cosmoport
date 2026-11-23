using System.Collections.Generic;
using UnityEngine;
using Zenject;

//координатор проверок
public class RouteValidator
{
    private const int MinRoutePoints = 2;
    private const int FirstSegmentEndIndex = 1;

    private readonly List<IRouteConstraint> _constraints;

    [Inject]
    public RouteValidator(List<IRouteConstraint> constraints)
    {
        _constraints = constraints;
    }

    public bool IsValid(Vector3 lastPointRoute, Vector3 newPoint, Ship ship)
    {
        foreach (var constraint in _constraints)
        {
            if (!constraint.IsValid(lastPointRoute, newPoint, ship))
                return false;//если препятсиве отклоняем маршрут
        }

        return true;
    }

    public bool IsRouteValid(IReadOnlyList<Vector3> route, Ship ship)
    {
        if (route == null || route.Count < MinRoutePoints)
            return false;

        for (int i = FirstSegmentEndIndex; i < route.Count; i++)
        {
            Vector3 previousPoint = route[i - FirstSegmentEndIndex];
            Vector3 currentPoint = route[i];

            if (!IsValid(previousPoint, currentPoint, ship))
                return false;
        }

        return true;
    }
}