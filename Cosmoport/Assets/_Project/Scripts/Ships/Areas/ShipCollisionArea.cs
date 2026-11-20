using UnityEngine;

public class ShipCollisionArea : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _radius;

    public float Radius => _radius;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}