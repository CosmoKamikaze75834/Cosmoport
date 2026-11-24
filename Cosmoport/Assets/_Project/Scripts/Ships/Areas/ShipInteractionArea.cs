using UnityEngine;

public class ShipInteractionArea : MonoBehaviour
{
    [SerializeField] private Transform _pivot;
    [SerializeField, Min(0)] private float _radius = 1;

    public Vector3 Center => _pivot.position;
    public float Radius => _radius;

    private void OnDrawGizmos()
    {
        if (_pivot == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(_pivot.position, _radius);
    }
}