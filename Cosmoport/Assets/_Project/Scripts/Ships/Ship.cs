using UnityEngine;

public class Ship : MonoBehaviour
{
    [SerializeField] private ShipInteractionArea _interactionArea;
    [SerializeField] private ShipCollisionArea _collisionArea;

    public ShipInteractionArea InteractionArea => _interactionArea;
    public ShipCollisionArea CollisionArea => _collisionArea;
}