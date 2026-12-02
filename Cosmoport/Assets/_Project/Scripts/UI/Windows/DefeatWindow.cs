using System;
using UnityEngine;
using UnityEngine.UI;

public class DefeatWindow : ClosableWindow
{
    [SerializeField] private Button _restartButton;

    public event Action RestartRequested;

    protected override void OnEnable()
    {
        base.OnEnable();

        _restartButton.onClick.AddListener(OnRestartClicked);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        _restartButton.onClick.RemoveListener(OnRestartClicked);
    }

    private void OnRestartClicked()
    {
        RestartRequested?.Invoke();
    }
}