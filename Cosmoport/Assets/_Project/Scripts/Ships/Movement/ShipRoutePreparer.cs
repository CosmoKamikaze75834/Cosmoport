using System;
using System.Collections.Generic;
using UnityEngine;

public class ShipRoutePreparer
{
    private const int MinRoutePoints = 2;
    private const int FirstPointIndex = 0;
    private const int SecondPointIndex = 1;

    public Vector3 GetInitialDirection(IReadOnlyList<Vector3> route)
    {
        if (route == null)
            throw new ArgumentNullException(nameof(route));

        if (route.Count < MinRoutePoints)
            throw new ArgumentException("Route must contain at least two points.", nameof(route));

        return route[SecondPointIndex] - route[FirstPointIndex];
    }
}