using UnityEngine;

public class MapBounds : MonoBehaviour
{
    private const int EmptyColliderCount = 0;

    [SerializeField] private BoxCollider[] _colliders;

    public bool Contains(Vector3 point)
    {
        if (_colliders == null || _colliders.Length == EmptyColliderCount)
            return false;

        foreach (BoxCollider collider in _colliders)
        {
            Vector3 worldCenter = collider.transform.TransformPoint(collider.center);
            Vector3 planarPoint = new Vector3(point.x, worldCenter.y, point.z);
            Vector3 localPoint = collider.transform.InverseTransformPoint(planarPoint);

            Bounds localBounds = new Bounds(collider.center, collider.size);

            if (localBounds.Contains(localPoint))
                return true;
        }

        return false;
    }
}