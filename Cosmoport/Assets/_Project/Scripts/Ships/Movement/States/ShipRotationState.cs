using System;
using UnityEngine;

public class ShipRotationState : IState
{
    private const float RotationThreshold = 0.1f;

    private readonly Transform _shipTransform;
    private readonly ShipRotator _shipRotator;

    private Vector3 _direction;
    private Quaternion _targetRotation;

    public event Action RotationCompleted;

    public ShipRotationState(Transform shipTransform, ShipRotator shipRotator)
    {
        _shipTransform = shipTransform;
        _shipRotator = shipRotator;
    }

    public void Enter()
    {
        _shipRotator.TryCalculateTargetRotation(_direction, out _targetRotation);
    }

    public void Update()
    {
        _shipRotator.RotateTowards(_targetRotation);

        float angle = Quaternion.Angle(_shipTransform.rotation, _targetRotation);

        if (angle <= RotationThreshold)
        {
            _shipTransform.rotation = _targetRotation;
            RotationCompleted?.Invoke();
        }
    }

    public void Exit()
    {

    }

    public void SetDirection(Vector3 direction)
    {
        _direction = direction;
    }
}