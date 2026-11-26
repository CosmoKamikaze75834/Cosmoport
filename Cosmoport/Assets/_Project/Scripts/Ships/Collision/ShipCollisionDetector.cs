using System;
using UnityEngine;

[RequireComponent(typeof(Ship))]
public class ShipCollisionDetector : MonoBehaviour
{
    private Ship _ship;

    public event Action<Ship, Ship> CollisionDetected;

    private void Awake()
    {
        _ship = GetComponent<Ship>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Ship otherShip))
        {
            CollisionDetected?.Invoke(_ship, otherShip);
            Debug.Log("ֲûחמג סמבûעטÿ");
        }
    }
}