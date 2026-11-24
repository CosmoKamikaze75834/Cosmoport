using UnityEngine;

public interface IRouteConstraint
{
    bool IsValid(Vector3 lastPointRoute, Vector3 newPoint, Ship ship);
}