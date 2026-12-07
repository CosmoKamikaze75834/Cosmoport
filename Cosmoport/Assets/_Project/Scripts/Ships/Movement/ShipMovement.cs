using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ShipMovement : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _movementSpeed;

    private readonly ShipRoutePreparer _routePreparer = new ShipRoutePreparer();

    private StateMachine<ShipStateType> _stateMachine;

    private ShipRotationState _rotationState;
    private ShipMovingState _movingState;
    private ShipLandingState _landingState;

    private ShipMovementBlocker _movementBlocker;

    public bool CanReceiveRoute => _stateMachine != null && _stateMachine.IsCurrentState(ShipStateType.Idle);

    public event Action<ShipMovement, Vector3, int> RouteProgressed;
    public event Action<ShipMovement> MovementCompleted;
    public event Action<ShipMovement> MovementStopped;
    public event Action<ShipMovement> LandingCompleted;

    private void Awake()
    {
        ShipStateMachineFactory factory = new ShipStateMachineFactory();

        _stateMachine = factory.Create(transform, _movementSpeed, _rotationSpeed, out _rotationState, out _movingState, out _landingState);

        Subscribe();

        _stateMachine.ChangeState(ShipStateType.Idle);
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Update()
    {
        if (_movementBlocker.IsBlocked)
            return;

        _stateMachine.Update();
    }

    public void SetRoute(IReadOnlyList<Vector3> route)
    {
        if (CanReceiveRoute == false)
            return;

        Vector3 direction = _routePreparer.GetInitialDirection(route);

        _movingState.SetRoute(route);
        _rotationState.SetDirection(direction);

        _stateMachine.ChangeState(ShipStateType.Rotation);
    }

    public void Stop()
    {
        if (!_stateMachine.IsCurrentState(ShipStateType.Rotation) && !_stateMachine.IsCurrentState(ShipStateType.Moving))
            return;

        ResetMovement();

        MovementStopped?.Invoke(this);
    }

    public void StartLanding(Vector3 position, Vector3 direction)
    {
        if (CanReceiveRoute == false)
            return;

        _landingState.SetTarget(position, direction);

        _stateMachine.ChangeState(ShipStateType.Landing);
    }

    private void Subscribe()
    {
        _rotationState.RotationCompleted += OnRotationCompleted;
        _movingState.MovementCompleted += OnMovementCompleted;
        _movingState.RouteProgressed += OnRouteProgressed;
        _landingState.LandingCompleted += OnLandingCompleted;
    }

    private void Unsubscribe()
    {
        _rotationState.RotationCompleted -= OnRotationCompleted;
        _movingState.MovementCompleted -= OnMovementCompleted;
        _movingState.RouteProgressed -= OnRouteProgressed;
        _landingState.LandingCompleted -= OnLandingCompleted;
    }

    private void OnRotationCompleted()
    {
        _stateMachine.ChangeState(ShipStateType.Moving);
    }

    private void OnMovementCompleted()
    {
        ResetMovement();

        MovementCompleted?.Invoke(this);
    }

    private void OnRouteProgressed(Vector3 position, int targetPointIndex)
    {
        RouteProgressed?.Invoke(this, position, targetPointIndex);
    }

    private void OnLandingCompleted()
    {
        _stateMachine.ChangeState(ShipStateType.Landed);
        LandingCompleted?.Invoke(this);
    }

    private void ResetMovement()
    {
        _stateMachine.ChangeState(ShipStateType.Idle);

        _movingState.ClearRoute();
    }

    [Inject]
    private void Construct(ShipMovementBlocker movementBlocker)
    {
        _movementBlocker = movementBlocker;
    }
}