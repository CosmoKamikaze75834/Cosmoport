using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LandingPadReservationHandler : MonoBehaviour
{
    private const int LastIndexOffset = 1;

    [SerializeField] private List<Ship> _ships;

    private LandingPadReservationService _reservationService;
    private RouteDrawingSession _routeDrawingSession;

    private void OnEnable()
    {
        _routeDrawingSession.RouteCompleted += OnRouteCompleted;

        foreach (var ship in _ships)
            ship.ShipMovement.MovementStopped += OnMovementStopped;
    }

    private void OnDisable()
    {
        _routeDrawingSession.RouteCompleted -= OnRouteCompleted;

        foreach (var ship in _ships)
            ship.ShipMovement.MovementStopped -= OnMovementStopped;
    }

    private void OnRouteCompleted(Ship ship, IReadOnlyList<Vector3> route)
    {
        Vector3 endPoint = route[route.Count - LastIndexOffset];

        _reservationService.Reserve(ship, endPoint);
    }

    private void OnMovementStopped(ShipMovement movement)
    {
        foreach (Ship ship in _ships)
        {
            if (ship.ShipMovement != movement)
                continue;

            _reservationService.ReleaseReservation(ship);

            break;
        }
    }

    [Inject]
    private void Construct(RouteDrawingSession routeDrawingSession, LandingPadReservationService reservationService)
    {
        _routeDrawingSession = routeDrawingSession;
        _reservationService = reservationService;
    }
}