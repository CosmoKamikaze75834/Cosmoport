using System.Collections.Generic;
using UnityEngine;
using Zenject;

//координатор проверок
public class RouteValidator
{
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
}