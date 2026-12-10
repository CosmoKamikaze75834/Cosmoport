using System;
using System.Collections.Generic;
using UnityEngine;

public static class SpawnObjectGeometryReader
{
    private const float MinimumRadius = 0f;
    private const float HalfSizeMultiplier = 0.5f;

    private const int EmptyCount = 0;
    private const int MinCornerSign = -1;
    private const int MaxCornerSign = 1;
    private const int CornerSignStep = 2;

    public static bool TryGetShipRadius(IReadOnlyList<Ship> ships, out float radius)
    {
        radius = MinimumRadius;

        if (ships == null || ships.Count == EmptyCount)
            return false;

        foreach (Ship ship in ships)
        {
            if (ship == null || ship.CollisionArea == null)
                return false;

            Vector3 offset = ship.CollisionArea.transform.position - ship.transform.position;
            float centerOffset = new Vector2(offset.x, offset.z).magnitude;

            float requiredRadius = ship.CollisionArea.Radius + centerOffset;

            radius = Mathf.Max(radius, requiredRadius);
        }

        return radius > MinimumRadius;
    }

    public static bool TryGetLandingPadBounds(IReadOnlyList<LandingPad> landingPads, out Bounds bounds)
    {
        return TryGetCombinedBounds(landingPads, GetLandingPadCollider, out bounds);
    }

    public static bool TryGetObstacleBounds(IReadOnlyList<Obstacle> obstacles, out Bounds bounds)
    {
        return TryGetCombinedBounds(obstacles, obstacle => obstacle.Collider, out bounds);
    }

    private static BoxCollider GetLandingPadCollider(LandingPad landingPad)
    {
        if (landingPad.LandingArea == null)
            return null;

        return landingPad.LandingArea.GetComponent<BoxCollider>();
    }

    private static bool TryGetCombinedBounds<T>(IReadOnlyList<T> objects, Func<T, BoxCollider> getCollider, out Bounds bounds) where T : Component
    {
        bounds = default;

        if (objects == null || objects.Count == EmptyCount)
            return false;

        bool hasBounds = false;

        foreach (T item in objects)
        {
            if (item == null)
                return false;

            BoxCollider collider = getCollider(item);

            if (collider == null)
                return false;

            Bounds colliderBounds = CalculateBoxBounds(item.transform, collider);

            if (hasBounds == false)
            {
                bounds = colliderBounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(colliderBounds);
            }
        }

        return hasBounds;
    }

    private static Bounds CalculateBoxBounds(Transform objectTransform, BoxCollider collider)
    {
        Vector3 halfSize = collider.size * HalfSizeMultiplier;

        Vector3 center = collider.transform.TransformPoint(collider.center) - objectTransform.position;

        Bounds bounds = new Bounds(center, Vector3.zero);

        for (int x = MinCornerSign; x <= MaxCornerSign; x += CornerSignStep)
        {
            for (int y = MinCornerSign; y <= MaxCornerSign; y += CornerSignStep)
            {
                for (int z = MinCornerSign; z <= MaxCornerSign; z += CornerSignStep)
                {
                    Vector3 corner = collider.center + new Vector3(halfSize.x * x, halfSize.y * y, halfSize.z * z);

                    Vector3 relativeCorner = collider.transform.TransformPoint(corner) - objectTransform.position;

                    bounds.Encapsulate(relativeCorner);
                }
            }
        }

        return bounds;
    }
}