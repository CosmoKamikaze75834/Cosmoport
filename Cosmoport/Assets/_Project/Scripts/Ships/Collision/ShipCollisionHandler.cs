using UnityEngine;

public class ShipCollisionHandler : MonoBehaviour
{
    [SerializeField] private ShipCollisionDetector[] _collisionDetectors;

    private void OnEnable()
    {
        foreach (ShipCollisionDetector detector in _collisionDetectors)
            detector.CollisionDetected += HandleCollision;
    }

    private void OnDisable()
    {
        foreach (ShipCollisionDetector detector in _collisionDetectors)
            detector.CollisionDetected -= HandleCollision;
    }

    private void HandleCollision(Ship firstShip, Ship secondShip)
    {
        firstShip.ShipMovement.Stop();
        secondShip.ShipMovement.Stop();
    }
}