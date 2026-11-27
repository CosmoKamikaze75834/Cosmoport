using UnityEngine;

[RequireComponent(typeof(Collider))]
public class LandingArea : MonoBehaviour
{
    private Collider _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
    }

    public bool ContainsPoint(Vector3 point)
    {
        Vector3 closestPoint = _collider.ClosestPoint(point);

        return point == closestPoint;
    }
}