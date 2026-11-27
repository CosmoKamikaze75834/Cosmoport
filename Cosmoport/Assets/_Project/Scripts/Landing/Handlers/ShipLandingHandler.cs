using System.Collections.Generic;
using UnityEngine;
using Zenject;

//обработка завершения маршрута
public class ShipLandingHandler : MonoBehaviour
{
    [SerializeField] private List<Ship> _ships;

    private LandingPadReservationHandler _reservationHandler;
    private LandingValidator _landingValidator;

    private void OnEnable()
    {
        foreach (var ship in _ships)
            ship.ShipMovement.MovementCompleted += OnMovementCompleted;
    }

    private void OnDisable()
    {
        foreach (var ship in _ships)
            ship.ShipMovement.MovementCompleted -= OnMovementCompleted;
    }

    private void OnMovementCompleted(ShipMovement shipMovement)
    {
        foreach (Ship ship in _ships)
        {
            if (ship.ShipMovement != shipMovement)
                continue;

            if (_landingValidator.Validate(ship, out LandingPad landingPad))
            {
                shipMovement.StartLanding(landingPad.transform.position, landingPad.transform.right);
                landingPad.Occupy(ship);
            }
            else
            {
                _reservationHandler.ReleaseReservation(ship);
            }

            break;
        }
    }

    [Inject]
    private void Construct(LandingValidator landingValidator, LandingPadReservationHandler landingPadReservationHandler)
    {
        _landingValidator = landingValidator;
        _reservationHandler = landingPadReservationHandler;
    }
}