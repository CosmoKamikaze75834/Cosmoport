using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

//управление жизненным циклом резервирования посадочной площадки.
public class LandingPadReservationHandler : MonoBehaviour
{
    private const int LastIndexOffset = 1;

    [SerializeField] private List<Ship> _ships;

    private LandingPadDetector _landingPadDetector;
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

    //резервация площадки
    private void OnRouteCompleted(Ship ship, IReadOnlyList<Vector3> route)
    {
        Vector3 endPoint = route[route.Count - LastIndexOffset];

        LandingPad landingPad = _landingPadDetector.FindPad(endPoint);

        if (landingPad == null)
            return;

        if (landingPad.ShipType != ship.ShipType)
            return;

        landingPad.Reserve(ship);
    }

    //освобождение площадки
    private void OnMovementStopped(ShipMovement movement)
    {
        foreach (Ship ship in _ships)
        {
            if (ship.ShipMovement != movement)
                continue;

            ReleaseReservation(ship);

            break;
        }
    }

    public void ReleaseReservation(Ship ship)
    {
        LandingPad landingPad = _landingPadDetector.FindReservedPad(ship);

        if (landingPad == null)
            return;

        landingPad.Release(ship);
    }

    [Inject]
    private void Construct(RouteDrawingSession routeDrawingSession, LandingPadDetector landingPadDetector)
    {
        _routeDrawingSession = routeDrawingSession;
        _landingPadDetector = landingPadDetector;
    }

}