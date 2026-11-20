using UnityEngine;

public class Ship : MonoBehaviour
{
    [SerializeField] private ShipInteractionArea _interactionArea;
    [SerializeField] private ShipCollisionArea _collisionArea;
    [SerializeField] private ShipMovement _shipMovement;

    public ShipInteractionArea InteractionArea => _interactionArea;
    public ShipCollisionArea CollisionArea => _collisionArea;

    public ShipMovement ShipMovement => _shipMovement;
}