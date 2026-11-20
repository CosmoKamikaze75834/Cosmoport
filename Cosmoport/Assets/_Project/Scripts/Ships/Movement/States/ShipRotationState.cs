using System;
using UnityEngine;

public class ShipRotationState : IShipState
{
    private const float RotationThreshold = 0.1f;//допустимая угловая погрешность

    private readonly Transform _shipTransform;
    private readonly float _speed;

    private Vector3 _direction;//куда нужно направить космолёт
    private Quaternion _targetRotation;//вращение которого должен достич космолёт

    public event Action RotationCompleted;

    public ShipRotationState(Transform shipTransform, float speed)
    {
        _shipTransform = shipTransform;
        _speed = speed;
    }

    //подготовка к повороту
    public void Enter()
    {
        _targetRotation = Quaternion.LookRotation(_direction);
    }

    //Плавный поворот и проверка его завершения.
    public void Update()
    {
        _shipTransform.rotation = Quaternion.RotateTowards(_shipTransform.rotation, _targetRotation, _speed * Time.deltaTime);

        float angle = Quaternion.Angle(_shipTransform.rotation, _targetRotation);//насколько ещё нужно повернуть космолёт

        if (angle <= RotationThreshold)
        {
            // Вращение считаем завершённым
            _shipTransform.rotation = _targetRotation;
            RotationCompleted?.Invoke();
        }
    }

    //Завершение работы состояния.
    public void Exit()
    {

    }

    public void SetDirection(Vector3 direction)
    {
        _direction = direction;
    }
}