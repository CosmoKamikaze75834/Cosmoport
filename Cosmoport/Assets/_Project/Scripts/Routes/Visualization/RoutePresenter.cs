using UnityEngine;
using Zenject;

public class RoutePresenter : MonoBehaviour
{
    [SerializeField] private RouteRenderer _routeRenderer;

    private RouteBuilder _routeBuilder;

    private void OnEnable()
    {
        _routeBuilder.PointAdded += OnPointAdded;
    }

    private void OnDisable()
    {
        _routeBuilder.PointAdded -= OnPointAdded;
    }

    private void OnPointAdded(Vector3 position)
    {
        if (_routeBuilder.PointCount == 1)
            _routeRenderer.ClearRoute();

        _routeRenderer.AddPoint(position);
    }

    [Inject]
    private void Construct(RouteBuilder routeBuilder)
    {
        _routeBuilder = routeBuilder;
    }
}