//допустима ли посадка на найденную площадку
//координатор проверок
using Zenject;

public class LandingValidator
{
    private readonly LandingPadDetector _landingPadDetector;

    [Inject]
    public LandingValidator(LandingPadDetector landingPadDetector)
    {
        _landingPadDetector = landingPadDetector;
    }

    //допустима ли посадка?
    public bool Validate(Ship ship, out LandingPad landingPad)
    {
        landingPad = _landingPadDetector.FindPad(ship.transform.position);

        if(landingPad == null)
            return false;

        if(landingPad.ShipType != ship.ShipType) 
            return false;

        if (!landingPad.IsReservedFor(ship))
            return false;

        return true;
    }
}