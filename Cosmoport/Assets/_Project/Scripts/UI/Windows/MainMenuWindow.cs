using System;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuWindow : Window
{
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _removeAdsButton;
    [SerializeField] private Button _ticketsButton;
    [SerializeField] private Button _levelButton;

    public event Action SettingsRequested;
    public event Action RemoveAdsRequested;
    public event Action StationRequested;
    public event Action LevelRequested;

    private void OnEnable()
    {
        _settingsButton.onClick.AddListener(OnSettingsClicked);
        _removeAdsButton.onClick.AddListener(OnRemoveAdsClicked);
        _ticketsButton.onClick.AddListener(OnTicketsClicked);
        _levelButton.onClick.AddListener(OnLevelClicked);
    }

    private void OnDisable()
    {
        _settingsButton.onClick.RemoveListener(OnSettingsClicked);
        _removeAdsButton.onClick.RemoveListener(OnRemoveAdsClicked);
        _ticketsButton.onClick.RemoveListener(OnTicketsClicked);
        _levelButton.onClick.RemoveListener(OnLevelClicked);
    }

    private void OnSettingsClicked()
    {
        SettingsRequested?.Invoke();
    }

    private void OnRemoveAdsClicked()
    {
        RemoveAdsRequested?.Invoke();
    }

    private void OnTicketsClicked()
    {
        StationRequested?.Invoke();
    }

    private void OnLevelClicked()
    {
        LevelRequested?.Invoke();
    }
}