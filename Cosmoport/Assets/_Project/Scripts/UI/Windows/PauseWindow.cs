using System;
using UnityEngine;
using UnityEngine.UI;

public class PauseWindow : ClosableWindow
{
    [SerializeField] private Button _pauseButton;
    [SerializeField] private Button _restartButton;

    public event Action PauseRequested;
    public event Action RestartRequested;

    protected override void OnEnable()
    {
        base.OnEnable();

        _pauseButton.onClick.AddListener(OnPauseClicked);
        _restartButton.onClick.AddListener(OnRestartClicked);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        _pauseButton.onClick.RemoveListener(OnPauseClicked);
        _restartButton.onClick.RemoveListener(OnRestartClicked);
    }

    private void OnPauseClicked()
    {
        PauseRequested?.Invoke();
    }

    private void OnRestartClicked()
    {
        RestartRequested?.Invoke();
    }
}