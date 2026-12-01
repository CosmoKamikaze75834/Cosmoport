using System;
using UnityEngine;
using UnityEngine.UI;

public class PauseWindow : ClosableWindow
{
    [SerializeField] private Button _pauseButton;

    public event Action PauseRequested;

    protected override void OnEnable()
    {
        base.OnEnable();

        _pauseButton.onClick.AddListener(OnPauseClicked);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        _pauseButton.onClick.RemoveListener(OnPauseClicked);
    }

    private void OnPauseClicked()
    {
        PauseRequested?.Invoke();
    }
}