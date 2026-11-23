using UnityEngine;

public class ShipRouteLineFactory : MonoBehaviour
{
    [SerializeField] private RouteRenderer _routeLinePrefab;

    public RouteRenderer Create()
    {
        return Instantiate(_routeLinePrefab, transform);
    }
}