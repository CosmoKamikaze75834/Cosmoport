using System.Collections.Generic;
using UnityEngine;

public class RouteSmoother
{
    private const int MinRoutePoints = 3;
    private const int FirstPointIndex = 0;
    private const int NextPointOffset = 1;

    private const float SmoothingRatio = 0.25f;
    private const float FullSegmentRatio = 1f;

    public IReadOnlyList<Vector3> Smooth(IReadOnlyList<Vector3> route)
    {
        if (route.Count < MinRoutePoints)
            return route;

        List<Vector3> smoothedRoute = new List<Vector3>();

        smoothedRoute.Add(route[FirstPointIndex]);

        for (int i = FirstPointIndex; i < route.Count - NextPointOffset; i++)
        {
            Vector3 currentPoint = route[i];
            Vector3 nextPoint = route[i + NextPointOffset];

            AddSmoothedPoint(smoothedRoute, currentPoint, nextPoint, SmoothingRatio);
            AddSmoothedPoint(smoothedRoute, currentPoint, nextPoint, FullSegmentRatio - SmoothingRatio);
        }

        smoothedRoute.Add(route[route.Count - NextPointOffset]);

        return smoothedRoute;
    }

    private void AddSmoothedPoint(List<Vector3> smoothedRoute, Vector3 currentPoint, Vector3 nextPoint, float ratio)
    {
        Vector3 point = Vector3.Lerp(currentPoint, nextPoint, ratio);

        smoothedRoute.Add(point);
    }
}