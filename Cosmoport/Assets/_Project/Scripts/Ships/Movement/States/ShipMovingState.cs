using System;
using System.Collections.Generic;
using UnityEngine;

public class ShipMovingState : IState
{
    private const int FirstTargetPointIndex = 1;

    private readonly Transform _shipTransform;
    private readonly ShipRotator _shipRotator;

    private readonly float _movementSpeed;

    private IReadOnlyList<Vector3> _route;

    private int _targetPointIndex;

    public event Action MovementCompleted;
    public event Action<Vector3, int> RouteProgressed;

    public ShipMovingState(Transform shipTransform, float movementSpeed, ShipRotator shipRotator)
    {
        _shipTransform = shipTransform;
        _movementSpeed = movementSpeed;
        _shipRotator = shipRotator;
    }

    public void SetRoute(IReadOnlyList<Vector3> route)
    {
        _route = route;
        _targetPointIndex = FirstTargetPointIndex;
    }

    public void Enter()
    {

    }

    public void Update()
    {
        if (_route == null || _targetPointIndex >= _route.Count)
            return;

        Vector3 targetPoint = _route[_targetPointIndex];

        RotateToTarget(targetPoint);
        MoveToTarget(targetPoint);

        RouteProgressed?.Invoke(_shipTransform.position, _targetPointIndex);

        CheckTargetReached(targetPoint);
    }

    public void Exit()
    {

    }

    public void ClearRoute()
    {
        _route = null;
    }

    private void RotateToTarget(Vector3 targetPoint)
    {
        Vector3 direction = targetPoint - _shipTransform.position;

        if (_shipRotator.TryCalculateTargetRotation(direction, out Quaternion targetRotation))
            _shipRotator.RotateTowards(targetRotation);
    }

    private void MoveToTarget(Vector3 targetPoint)
    {
        _shipTransform.position = Vector3.MoveTowards(_shipTransform.position, targetPoint, _movementSpeed * Time.deltaTime);
    }

    private void CheckTargetReached(Vector3 targetPoint)
    {
        if (_shipTransform.position != targetPoint)
            return;

        _targetPointIndex++;

        if (_targetPointIndex >= _route.Count)
            MovementCompleted?.Invoke();
    }
}