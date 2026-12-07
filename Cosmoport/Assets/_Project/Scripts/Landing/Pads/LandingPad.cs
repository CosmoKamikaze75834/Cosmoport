using UnityEngine;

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

    public void Reserve(Ship ship)
    {
        if (ship == null)
            return;

        if(_landingPadState != LandingPadState.Free)
            return;

        _reservedShip = ship;
        _landingPadState = LandingPadState.Reserved;
    }

    public void Release(Ship ship)
    {
        if(IsReservedFor(ship) == false)
            return;

        _reservedShip = null;

        _landingPadState = LandingPadState.Free;
    }

    public void Occupy(Ship ship)
    {
        if (IsReservedFor(ship) == false)
            return;

        _landingPadState = LandingPadState.Occupied;

        _reservedShip = null;
    }
}