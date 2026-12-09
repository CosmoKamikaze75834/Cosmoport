using UnityEngine;

[RequireComponent(typeof(MapBounds))]
public class MapBoundsValidator : MonoBehaviour, IRouteConstraint
{
    private MapBounds _mapBounds;

    private void Awake()
    {
        _mapBounds = GetComponent<MapBounds>();
    }

    public bool IsValid(Vector3 lastPointRoute, Vector3 newPoint, Ship ship)
    {
        return _mapBounds.Contains(newPoint);
    }
}