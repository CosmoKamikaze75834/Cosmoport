using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraMapFitter : MonoBehaviour
{
    private const float InvalidAspect = -1f;
    private const float MinAspect = 0f;

    [SerializeField] private SpriteRenderer _map;
    [SerializeField, Min(0)] private float _padding = 0.5f;
    [SerializeField, Min(0)] private float _verticalOffset = 0.5f;

    private Camera _camera;
    private float _lastAspect = InvalidAspect;
    private Quaternion _lastRotation;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        float aspect = _camera.aspect;
        Quaternion rotation = transform.rotation;

        if (aspect <= MinAspect)
            return;

        if (Mathf.Approximately(aspect, _lastAspect) && rotation == _lastRotation)
            return;

        CenterCamera();
        FitCamera();

        _lastAspect = aspect;
        _lastRotation = rotation;
    }

    private void CenterCamera()
    {
        Vector3 mapCenter = _map.bounds.center;
        Vector3 cameraPosition = transform.position;

        cameraPosition.x = mapCenter.x;
        cameraPosition.z = mapCenter.z;

        transform.position = cameraPosition + transform.up * _verticalOffset;
    }

    private void FitCamera()
    {
        Vector2 halfExtents = CalculateRequiredViewExtents();

        float sizeByWidth = (halfExtents.x + _padding) / _camera.aspect;
        float sizeByHeight = halfExtents.y + _padding + _verticalOffset;

        _camera.orthographicSize = Mathf.Max(sizeByWidth, sizeByHeight);
    }

    private Vector2 CalculateRequiredViewExtents()
    {
        Vector3 extents = _map.bounds.extents;

        float halfWidth = ProjectExtents(extents, transform.right);
        float halfHeight = ProjectExtents(extents, transform.up);

        return new Vector2(halfWidth, halfHeight);
    }

    private float ProjectExtents(Vector3 extents, Vector3 axis)
    {
        return extents.x * Mathf.Abs(axis.x) + extents.y * Mathf.Abs(axis.y) + extents.z * Mathf.Abs(axis.z);
    }
}