using System;
using UnityEngine;

public class ScreenOrientationDetector : MonoBehaviour
{
    private int _lastWidth;
    private int _lastHeight;

    public GameScreenOrientation CurrentOrientation => Screen.width >= 
        Screen.height ? GameScreenOrientation.Landscape : GameScreenOrientation.Portrait;

    public event Action<GameScreenOrientation> ScreenSizeChanged;

    private void Awake()
    {
        _lastWidth = Screen.width;
        _lastHeight = Screen.height;
    }

    private void Update()
    {
        if (Screen.width == _lastWidth && Screen.height == _lastHeight)
            return;

        _lastWidth = Screen.width;
        _lastHeight = Screen.height;

        ScreenSizeChanged?.Invoke(CurrentOrientation);
    }
}