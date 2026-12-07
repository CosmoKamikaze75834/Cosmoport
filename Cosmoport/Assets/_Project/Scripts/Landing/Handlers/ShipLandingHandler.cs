using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ShipLandingHandler : MonoBehaviour
{
    [SerializeField] private List<Ship> _ships;

    private LandingPadReservationService _reservationService;
    private LandingValidator _landingValidator;

    private void OnEnable()
    {
        foreach (Ship ship in _ships)
            ship.ShipMovement.MovementCompleted += OnMovementCompleted;
    }

    private void OnDisable()
    {
        foreach (Ship ship in _ships)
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
                _reservationService.ReleaseReservation(ship);

            break;
        }
    }

    [Inject]
    private void Construct(LandingValidator landingValidator, LandingPadReservationService reservationService)
    {
        _landingValidator = landingValidator;
        _reservationService = reservationService;
    }
}