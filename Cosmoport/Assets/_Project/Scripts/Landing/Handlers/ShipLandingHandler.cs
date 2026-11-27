using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ShipLandingHandler : MonoBehaviour
{
    [SerializeField] private List<Ship> _ships;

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
        foreach (var ship in _ships)
        {
            if (ship.ShipMovement == shipMovement)
            {
                _landingValidator.Validate(ship);
                break;
            }
        }
    }

    [Inject]
    private void Construct(LandingValidator landingValidator)
    {
        _landingValidator = landingValidator;
    }
}