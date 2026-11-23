using System;
using System.Collections.Generic;
using UnityEngine;

public class ShipMovingState : IShipState
{
    private const float MinDirectionMagnitude = 0.001f;

    private readonly Transform _shipTransform;
    private readonly float _movementSpeed;
    private readonly float _rotationSpeed;

    private IReadOnlyList<Vector3> _route;

    private int _targetPointIndex;//индекс точки к которой сейчас движется космолёт

    public event Action MovementCompleted;
    public event Action<Vector3, int> RouteProgressed;

    public ShipMovingState(Transform shipTransform, float movementSpeed, float rotationSpeed)
    {
        _shipTransform = shipTransform;
        _movementSpeed = movementSpeed;
        _rotationSpeed = rotationSpeed;
    }

    //для получения маршрута
    public void SetRoute(IReadOnlyList<Vector3> route)
    {
        _route = route;
        _targetPointIndex = 1;
    }

    public void Enter()
    {

    }

    public void Update()
    {
        if (_route == null || _targetPointIndex >= _route.Count)
            return;

        Vector3 targetPoint = _route[_targetPointIndex];

        Vector3 direction = targetPoint - _shipTransform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > MinDirectionMagnitude * MinDirectionMagnitude)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            _shipTransform.rotation = Quaternion.RotateTowards(
                _shipTransform.rotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime);
        }

        _shipTransform.position = Vector3.MoveTowards(_shipTransform.position, targetPoint, _movementSpeed * Time.deltaTime);
        RouteProgressed?.Invoke(_shipTransform.position, _targetPointIndex);

        if (_shipTransform.position == targetPoint)
        {
            _targetPointIndex++;

            if (_targetPointIndex >= _route.Count)
                MovementCompleted?.Invoke();
        }
    }

    public void Exit()
    {

    }

    public void ClearRoute()
    {
        _route = null;
    }
}