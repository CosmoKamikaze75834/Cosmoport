using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraMapFitter : MonoBehaviour
{
    private const float MinPadding = 0f;
    private const float DefaultPadding = 0.5f;

    private const float InvalidAspect = -1f;
    private const float MinAspect = 0f;

    private const float InitialExtent = 0f;
    private const float MapHeightOffset = 0f;

    private const int NegativeCornerSign = -1;
    private const int PositiveCornerSign = 1;
    private const int CornerSignStep = 2;

    [SerializeField] private SpriteRenderer _map;
    [SerializeField, Min(MinPadding)]private float _padding = DefaultPadding;

    private Camera _camera;
    private float _lastAspect = InvalidAspect;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        float aspect = _camera.aspect;

        if (aspect <= MinAspect ||
            Mathf.Approximately(aspect, _lastAspect))
            return;

        FitCamera();
        _lastAspect = aspect;
    }

    private void FitCamera()
    {
        Bounds bounds = _map.bounds;

        float halfWidth = InitialExtent;
        float halfHeight = InitialExtent;

        for (int x = NegativeCornerSign;
             x <= PositiveCornerSign;
             x += CornerSignStep)
        {
            for (int z = NegativeCornerSign;
                 z <= PositiveCornerSign;
                 z += CornerSignStep)
            {
                Vector3 corner = bounds.center + new Vector3(
                    bounds.extents.x * x,
                    MapHeightOffset,
                    bounds.extents.z * z
                );

                Vector3 direction = corner - transform.position;

                float horizontal = Mathf.Abs(
                    Vector3.Dot(direction, transform.right));

                float vertical = Mathf.Abs(
                    Vector3.Dot(direction, transform.up));

                halfWidth = Mathf.Max(halfWidth, horizontal);
                halfHeight = Mathf.Max(halfHeight, vertical);
            }
        }

        float sizeByWidth =
            (halfWidth + _padding) / _camera.aspect;

        float sizeByHeight = halfHeight + _padding;

        _camera.orthographicSize =
            Mathf.Max(sizeByWidth, sizeByHeight);
    }
}