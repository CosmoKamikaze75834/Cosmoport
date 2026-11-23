using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

//работа машин состояний
public class ShipMovement : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _movementSpeed;

    private readonly Dictionary<ShipStateType, IShipState> _states = new Dictionary<ShipStateType, IShipState>();

    private IShipState _state;
    private IReadOnlyList<Vector3> _route;
    private ShipRotationState _rotationState;
    private ShipMovingState _movingState;

    public bool CanReceiveRoute => _state == _states[ShipStateType.Idle];

    public event Action<ShipMovement, Vector3, int> RouteProgressed;
    public event Action<ShipMovement> MovementCompleted;

    private void Awake()
    {
        _rotationState = new ShipRotationState(transform, _rotationSpeed);
        ShipIdleState shipIdleState = new ShipIdleState();
        _movingState = new ShipMovingState(transform, _movementSpeed, _rotationSpeed);

        _rotationState.RotationCompleted += OnRotationCompleted;
        _movingState.MovementCompleted += OnMovementCompleted;
        _movingState.RouteProgressed += OnRouteProgressed;

        _states.Add(ShipStateType.Idle, shipIdleState);
        _states.Add(ShipStateType.Rotation, _rotationState);
        _states.Add(ShipStateType.Moving, _movingState);

        ChangeState(ShipStateType.Idle);
    }

    private void OnDestroy()
    {
        _rotationState.RotationCompleted -= OnRotationCompleted;
        _movingState.MovementCompleted -= OnMovementCompleted;
        _movingState.RouteProgressed -= OnRouteProgressed;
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
        _movingState.SetRoute(_route);

        Vector3 direction = (_route[1] - _route[0]).normalized;

        _rotationState.SetDirection(direction);
        ChangeState(ShipStateType.Rotation);
    }

    private void OnRotationCompleted()
    {
        ChangeState(ShipStateType.Moving);
    }

    private void OnMovementCompleted()
    {
        ChangeState(ShipStateType.Idle);

        _movingState.ClearRoute();
        _route = null;

        MovementCompleted?.Invoke(this);
    }

    private void OnRouteProgressed(Vector3 position, int targetPointIndex)
    {
        RouteProgressed?.Invoke(this, position, targetPointIndex);
    }
}