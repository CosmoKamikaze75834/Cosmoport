using UnityEngine;
using Zenject;

public class MenuNavigation : MonoBehaviour
{
    [SerializeField] private MainMenuWindow _mainMenuWindow;
    [SerializeField] private SettingsWindow _settingsWindow;
    [SerializeField] private RemoveAdsWindow _removeAdsWindow;
    [SerializeField] private BottomNavigationPanel _bottomNavigationPanel;
    [SerializeField] private ZonesWindow _zonesWindow;

    private void Start()
    {
        OpenMainMenu();
    }

    private void OnEnable()
    {
        _mainMenuWindow.SettingsRequested += OpenSettings;
        _mainMenuWindow.RemoveAdsRequested += OpenRemoveAds;

        _settingsWindow.CloseRequested += CloseSettings;
        _removeAdsWindow.CloseRequested += CloseRemoveAds;

        _bottomNavigationPanel.ZonesRequested += OpenZones;
        _bottomNavigationPanel.HomeRequested += OpenMainMenu;
    }

    private void OnDisable()
    {
        _mainMenuWindow.SettingsRequested -= OpenSettings;
        _mainMenuWindow.RemoveAdsRequested -= OpenRemoveAds;

        _settingsWindow.CloseRequested -= CloseSettings;
        _removeAdsWindow.CloseRequested -= CloseRemoveAds;

        _bottomNavigationPanel.ZonesRequested -= OpenZones;
        _bottomNavigationPanel.HomeRequested -= OpenMainMenu;
    }

    private void OpenSettings()
    {
        _settingsWindow.Show();
    }

    private void CloseSettings()
    {
        _settingsWindow.Hide();
    }

    private void OpenRemoveAds()
    {
        _removeAdsWindow.Show();
    }

    private void CloseRemoveAds()
    {
        _removeAdsWindow.Hide();
    }

    private void OpenZones()
    {
        _mainMenuWindow.Hide();
        _zonesWindow.Show();
    }

    private void OpenMainMenu()
    {
        _zonesWindow.Hide();
        _mainMenuWindow.Show();
    }
}