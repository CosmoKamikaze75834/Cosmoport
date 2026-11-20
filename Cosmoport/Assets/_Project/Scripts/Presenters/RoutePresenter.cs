using UnityEngine;
using Zenject;

public class RoutePresenter : MonoBehaviour
{
    [SerializeField] private RouteRenderer _routeRenderer;

    private RouteBuilder _routeBuilder;

    private void OnEnable()
    {
        _routeBuilder.PointAdded += _routeRenderer.AddPoint;
        _routeBuilder.RouteCleared += _routeRenderer.ClearRoute;
    }

    private void OnDisable()
    {
        _routeBuilder.PointAdded -= _routeRenderer.AddPoint;
        _routeBuilder.RouteCleared -= _routeRenderer.ClearRoute;
    }

    [Inject]
    private void Construct(RouteBuilder routeBuilder)
    {
        _routeBuilder = routeBuilder;
    }
}