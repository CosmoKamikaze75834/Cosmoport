using System.Collections.Generic;
using UnityEngine;
using Zenject;

//Проверяет попадание точки в области космолётов и выбирает ближайший из подходящих.
public class ShipDetector : MonoBehaviour
{
    private List<Ship> _ships;
    private ScreenToWorldConverter _converter;

    public Ship Detect(Vector2 screenPosition)
    {
        if (_converter.TryGetWorldPosition(screenPosition, out Vector3 worldPosition) == false)
            return null;

        return FindClosestShip(worldPosition);
    }

    private Ship FindClosestShip(Vector3 worldPosition)
    {
        Ship closestShip = null;
        float closestDistance = float.PositiveInfinity;

        foreach (var ship in _ships)
        {

            if (!ship.ShipMovement.CanReceiveRoute)
                continue;

            float distance = CalculateDistance(worldPosition, ship.InteractionArea.Center);

            if (distance > ship.InteractionArea.Radius || distance >= closestDistance)
                continue;

            closestShip = ship;
            closestDistance = distance;
        }

        return closestShip;
    }

    private float CalculateDistance(Vector3 position, Vector3 center)
    {
        Vector3 offset = position - center;
        Vector2 planarOffset = new Vector2(offset.x, offset.z);

        return planarOffset.magnitude;
    }

    [Inject]
    private void Construct(List<Ship> ships, ScreenToWorldConverter converter)
    {
        _ships = ships;
        _converter = converter;
    }
}