using UnityEngine;

public class ScreenToWorldConverter : MonoBehaviour
{
    [SerializeField] private Camera _camera;

    private readonly Plane _plane = new Plane(Vector3.up, Vector3.zero);

    public bool TryGetWorldPosition(Vector2 screenPosition, out Vector3 worldPosition)
    {
        Ray ray = _camera.ScreenPointToRay(screenPosition);

        if (_plane.Raycast(ray, out float distanceToPlane) == false)
        {
            worldPosition = Vector3.zero;
            return false;
        }

        worldPosition = ray.GetPoint(distanceToPlane);
        return true;
    }
}