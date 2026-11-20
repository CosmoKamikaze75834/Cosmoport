using UnityEngine;

//не допускать построение маршрута за пределами игрового поля

[RequireComponent(typeof(BoxCollider))]
public class MapBoundsValidator : MonoBehaviour, IRouteConstraint
{
    private BoxCollider _collider;

    private void Awake()
    {
        _collider = GetComponent<BoxCollider>();
    }

    public bool IsValid(Vector3 lastPointRoute, Vector3 newPoint, Ship ship)
    {
        return _collider.bounds.Contains(newPoint);
    }
}