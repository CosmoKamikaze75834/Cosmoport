using System.Collections.Generic;
using UnityEngine;
using Zenject;

//Проверяет попадание точки в области космолётов и выбирает ближайший из подходящих.
public class ShipDetector : MonoBehaviour
{
    private List<ShipInteractionArea> _shipInteractionAreas;
    private ScreenToWorldConverter _converter;

    public ShipInteractionArea Detect(Vector2 screenPosition)
    {
        if (_converter.TryGetWorldPosition(screenPosition, out Vector3 worldPosition) == false)
            return null;

        return FindClosestShip(worldPosition);
    }

    private ShipInteractionArea FindClosestShip(Vector3 worldPosition)
    {
        ShipInteractionArea closestShip = null;
        float closestDistance = float.PositiveInfinity;

        foreach (var area in _shipInteractionAreas)
        {
            float distance = CalculateDistance(worldPosition, area.Center);

            if (distance > area.Radius || distance >= closestDistance)
                continue;

            closestShip = area;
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
    private void Construct(List<ShipInteractionArea> shipInteractionAreas, ScreenToWorldConverter converter)
    {
        _shipInteractionAreas = shipInteractionAreas;
        _converter = converter;
    }
}