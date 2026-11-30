using UnityEngine;
using Zenject;

public class CameraOrientationHandler : MonoBehaviour
{
    private const float CameraPitch = 90f;
    private const float CameraYaw = 0f;
    private const float PortraitRoll = 0f;
    private const float LandscapeRoll = 90f;

    private ScreenOrientationDetector _screenOrientationDetector;

    private void OnEnable()
    {
        _screenOrientationDetector.ScreenSizeChanged += OnScreenSizeChanged;

        ApplyOrientation(_screenOrientationDetector.CurrentOrientation);
    }

    private void OnDisable()
    {
        _screenOrientationDetector.ScreenSizeChanged -= OnScreenSizeChanged;
    }

    private void OnScreenSizeChanged(GameScreenOrientation orientation)
    {
        ApplyOrientation(orientation);
    }

    private void ApplyOrientation(GameScreenOrientation orientation)
    {
        float roll = orientation == GameScreenOrientation.Landscape ? LandscapeRoll : PortraitRoll;

        transform.rotation = Quaternion.Euler(CameraPitch, CameraYaw, roll);
    }

    [Inject]
    private void Construct(ScreenOrientationDetector screenOrientationDetector)
    {
        _screenOrientationDetector = screenOrientationDetector;
    }
}