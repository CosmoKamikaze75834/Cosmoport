using System;
using UnityEngine;

public class ShipLandingState : IState
{
    private const float PositionThreshold = 0.01f;
    private const float RotationThreshold = 0.1f;

    private readonly Transform _transform;
    private readonly float _movementSpeed;
    private readonly ShipRotator _shipRotator;

    private Vector3 _targetPosition;
    private Vector3 _targetDirection;
    private Quaternion _targetRotation;

    private bool _isCompleted;

    public event Action LandingCompleted;

    public ShipLandingState(Transform transform, float movementSpeed, ShipRotator shipRotator)
    {
        _transform = transform;
        _movementSpeed = movementSpeed;
        _shipRotator = shipRotator;
    }

    public void SetTarget(Vector3 position, Vector3 direction)
    {
        _targetPosition = position;
        _targetDirection = direction;
    }

    public void Enter()
    {
        _isCompleted = false;

        _targetPosition.y = _transform.position.y;

        if (!_shipRotator.TryCalculateTargetRotation(_targetDirection, out _targetRotation))
            _targetRotation = _transform.rotation;
    }

    public void Update()
    {
        if (_isCompleted)
            return;

        _transform.position = Vector3.MoveTowards(_transform.position, _targetPosition, _movementSpeed * Time.deltaTime);

        _shipRotator.RotateTowards(_targetRotation);

        bool isPositionReached = Vector3.Distance(_transform.position, _targetPosition) <= PositionThreshold;
        bool isRotationReached = Quaternion.Angle(_transform.rotation, _targetRotation) <= RotationThreshold;

        if (isPositionReached && isRotationReached)
        {
            _transform.position = _targetPosition;
            _transform.rotation = _targetRotation;

            _isCompleted = true;

            LandingCompleted?.Invoke();
        }
    }

    public void Exit()
    {

    }
}