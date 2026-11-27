using UnityEngine;

//конкретное посадочное место
public class LandingPad : MonoBehaviour
{
    [SerializeField] private ShipType _shipType;
    [SerializeField] private LandingArea _landingArea;

    private LandingPadState _landingPadState = LandingPadState.Free;
    private Ship _reservedShip;

    public ShipType ShipType => _shipType;
    public LandingPadState LandingPadState => _landingPadState;
    public LandingArea LandingArea => _landingArea;

    public bool IsReservedFor(Ship ship)
    {
        return ship != null && _landingPadState == LandingPadState.Reserved && _reservedShip == ship;
    }
}