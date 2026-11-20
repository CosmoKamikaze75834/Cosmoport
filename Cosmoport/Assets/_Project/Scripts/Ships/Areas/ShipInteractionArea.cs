using UnityEngine;

public class ShipInteractionArea : MonoBehaviour
{
    private const float MinRadius = 0f;
    private const float DefaultRadius = 1f;

    [SerializeField] private Transform _pivot;
    [SerializeField, Min(MinRadius)] private float _radius = DefaultRadius;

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