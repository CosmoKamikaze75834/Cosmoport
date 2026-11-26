using System.Collections.Generic;
using UnityEngine;

public class ShipDetector
{
    private readonly List<Ship> _ships;
    private readonly ScreenToWorldConverter _converter;

    public ShipDetector(List<Ship> ships, ScreenToWorldConverter converter)
    {
        _ships = ships;
        _converter = converter;
    }

    public Ship Detect(Vector2 screenPosition)
    {
        if (_converter.TryGetWorldPosition(screenPosition, out Vector3 worldPosition) == false)
            return null;

        return FindClosestShip(worldPosition);
    }

    private Ship FindClosestShip(Vector3 worldPosition)
    {
        Ship closestShip = null;
        float closestSqrDistance = float.PositiveInfinity;

        foreach (Ship ship in _ships)
        {
            if (!ship.ShipMovement.CanReceiveRoute)
                continue;

            float sqrDistance = CalculateSqrDistance(worldPosition, ship.InteractionArea.Center);
            float radius = ship.InteractionArea.Radius;
            float sqrRadius = radius * radius;

            if (sqrDistance > sqrRadius || sqrDistance >= closestSqrDistance)
                continue;

            closestShip = ship;
            closestSqrDistance = sqrDistance;
        }

        return closestShip;
    }

    private float CalculateSqrDistance(Vector3 position, Vector3 center)
    {
        Vector3 offset = position - center;
        Vector2 planarOffset = new Vector2(offset.x, offset.z);

        return planarOffset.sqrMagnitude;
    }
}