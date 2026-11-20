using System.Collections.Generic;
using UnityEngine;

//работа машин состояний
public class ShipMovement : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed;


    private readonly Dictionary<ShipStateType, IShipState> _states = new Dictionary<ShipStateType, IShipState>();

    private IShipState _state;
    private IReadOnlyList<Vector3> _route;
    private ShipRotationState _rotationState;

    private void Awake()
    {
        _rotationState = new ShipRotationState(transform, _rotationSpeed);

        _rotationState.RotationCompleted += OnRotationCompleted;

        ShipIdleState shipIdleState = new ShipIdleState();
        ShipMovingState shipMovingState = new ShipMovingState();

        _states.Add(ShipStateType.Idle, shipIdleState);
        _states.Add(ShipStateType.Rotation, _rotationState);
        _states.Add(ShipStateType.Moving, shipMovingState);

        ChangeState(ShipStateType.Idle);
    }

    private void OnDestroy()
    {
        _rotationState.RotationCompleted -= OnRotationCompleted;
    }

    private void Update()
    {
        _state?.Update();
    }

    //переключение состояний
    public void ChangeState(ShipStateType stateType)
    {
        _state?.Exit();//завершаем тек. состояние

        _state = _states[stateType];//получаем новое состояние

        _state.Enter();//запускаем новое состояние
    }

    public void SetRoute(IReadOnlyList<Vector3> route)
    {
        _route = route;
        Vector3 direction = (_route[1] - _route[0]).normalized;
        _rotationState.SetDirection(direction);
        ChangeState(ShipStateType.Rotation);
    }

    private void OnRotationCompleted()
    {
        ChangeState(ShipStateType.Moving);
    }
}