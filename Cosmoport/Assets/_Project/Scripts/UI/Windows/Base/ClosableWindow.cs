using System;
using UnityEngine;
using UnityEngine.UI;

public abstract class ClosableWindow : Window
{
    [SerializeField] private Button _closeButton;

    public event Action CloseRequested;

    protected virtual void OnEnable()
    {
        _closeButton.onClick.AddListener(OnCloseClicked);
    }

    protected virtual void OnDisable()
    {
        _closeButton.onClick.RemoveListener(OnCloseClicked);
    }

    private void OnCloseClicked()
    {
        CloseRequested?.Invoke();
    }
}