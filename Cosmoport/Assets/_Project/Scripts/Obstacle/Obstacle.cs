using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Obstacle : MonoBehaviour
{
    [SerializeField] private BoxCollider _collider;

    public BoxCollider Collider => _collider;
}