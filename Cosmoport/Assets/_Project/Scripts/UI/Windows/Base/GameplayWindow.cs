using System;
using UnityEngine;
using UnityEngine.UI;

public class GameplayWindow : ClosableWindow
{
    [SerializeField] private Button _mainMenuButton;

    public event Action MainMenuRequested;

    protected override void OnEnable()
    {
        base.OnEnable();

        _mainMenuButton.onClick.AddListener(OnMainMenuClicked);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        _mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
    }

    private void OnMainMenuClicked()
    {
        MainMenuRequested?.Invoke();
    }
}