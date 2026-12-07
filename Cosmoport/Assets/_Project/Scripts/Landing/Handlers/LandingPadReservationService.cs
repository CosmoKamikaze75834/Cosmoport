using UnityEngine;
using Zenject;

public class LandingPadReservationService
{
    private readonly LandingPadDetector _landingPadDetector;

    [Inject]
    public LandingPadReservationService(LandingPadDetector landingPadDetector)
    {
        _landingPadDetector = landingPadDetector;
    }

    public void Reserve(Ship ship, Vector3 endPoint)
    {
        LandingPad landingPad = _landingPadDetector.FindPad(endPoint);

        if (landingPad == null)
            return;

        if (landingPad.ShipType != ship.ShipType)
            return;

        landingPad.Reserve(ship);
    }

    public void ReleaseReservation(Ship ship)
    {
        LandingPad landingPad = _landingPadDetector.FindReservedPad(ship);

        if (landingPad == null)
            return;

        landingPad.Release(ship);
    }
}