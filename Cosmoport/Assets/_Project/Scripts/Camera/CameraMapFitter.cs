using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraMapFitter : MonoBehaviour
{
    private const float InvalidAspect = -1f;
    private const float MinAspect = 0f;

    [SerializeField] private SpriteRenderer _map;
    [SerializeField, Min(0)] private float _padding = 0.5f;

    private Camera _camera;
    private float _lastAspect = InvalidAspect;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        float aspect = _camera.aspect;

        if (aspect <= MinAspect || Mathf.Approximately(aspect, _lastAspect))
            return;

        FitCamera();
        _lastAspect = aspect;
    }

    private void FitCamera()
    {
        Vector2 halfExtents = CalculateRequiredViewExtents();

        float sizeByWidth = (halfExtents.x + _padding) / _camera.aspect;
        float sizeByHeight = halfExtents.y + _padding;

        _camera.orthographicSize = Mathf.Max(sizeByWidth, sizeByHeight);
    }

    private Vector2 CalculateRequiredViewExtents()
    {
        Bounds bounds = _map.bounds;

        Vector3 cameraPosition = transform.position;
        Vector3 mapCenter = bounds.center;

        float halfWidth = bounds.extents.x + Mathf.Abs(mapCenter.x - cameraPosition.x);
        float halfHeight = bounds.extents.z + Mathf.Abs(mapCenter.z - cameraPosition.z);

        return new Vector2(halfWidth, halfHeight);
    }
}