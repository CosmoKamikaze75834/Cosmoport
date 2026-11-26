using System;
using System.Collections.Generic;
using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    private const int MinRoutePoints = 2;
    private const int FirstPointIndex = 0;
    private const int SecondPointIndex = 1;

    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _movementSpeed;

    private readonly StateMachine<ShipStateType> _stateMachine = new StateMachine<ShipStateType>();

    private ShipRotationState _rotationState;
    private ShipMovingState _movingState;

    public bool CanReceiveRoute => _stateMachine.IsCurrentState(ShipStateType.Idle);

    public event Action<ShipMovement, Vector3, int> RouteProgressed;
    public event Action<ShipMovement> MovementCompleted;
    public event Action<ShipMovement> MovementStopped;

    private void Awake()
    {
        ShipRotator shipRotator = new ShipRotator(transform, _rotationSpeed);

        _rotationState = new ShipRotationState(transform, shipRotator);
        _movingState = new ShipMovingState(transform, _movementSpeed, shipRotator);

        _stateMachine.AddState(ShipStateType.Idle, new ShipIdleState());
        _stateMachine.AddState(ShipStateType.Rotation, _rotationState);
        _stateMachine.AddState(ShipStateType.Moving, _movingState);

        _rotationState.RotationCompleted += OnRotationCompleted;
        _movingState.MovementCompleted += OnMovementCompleted;
        _movingState.RouteProgressed += OnRouteProgressed;

        _stateMachine.ChangeState(ShipStateType.Idle);
    }

    private void OnDestroy()
    {
        _rotationState.RotationCompleted -= OnRotationCompleted;
        _movingState.MovementCompleted -= OnMovementCompleted;
        _movingState.RouteProgressed -= OnRouteProgressed;
    }

    private void Update()
    {
        _stateMachine.Update();
    }

    public void SetRoute(IReadOnlyList<Vector3> route)
    {
        if (route == null)
            throw new ArgumentNullException(nameof(route));

        if (route.Count < MinRoutePoints)
            throw new ArgumentException(nameof(route));

        _movingState.SetRoute(route);

        Vector3 direction = route[SecondPointIndex] - route[FirstPointIndex];

        _rotationState.SetDirection(direction);

        _stateMachine.ChangeState(ShipStateType.Rotation);
    }

    public void Stop()
    {
        if (_stateMachine.IsCurrentState(ShipStateType.Idle))
            return;

        _stateMachine.ChangeState(ShipStateType.Idle);

        _movingState.ClearRoute();

        MovementStopped?.Invoke(this);

    }

    private void OnRotationCompleted()
    {
        _stateMachine.ChangeState(ShipStateType.Moving);
    }

    private void OnMovementCompleted()
    {
        _stateMachine.ChangeState(ShipStateType.Idle);

        _movingState.ClearRoute();

        MovementCompleted?.Invoke(this);
    }

    private void OnRouteProgressed(Vector3 position, int targetPointIndex)
    {
        RouteProgressed?.Invoke(this, position, targetPointIndex);
    }
}