using UnityEngine;
using Zenject;

public class MenuNavigation : MonoBehaviour
{
    [SerializeField] private MainMenuWindow _mainMenuWindow;
    [SerializeField] private ZonesWindow _zonesWindow;
    [SerializeField] private LeaderboardWindow _leaderboardWindow;

    [SerializeField] private SettingsWindow _settingsWindow;
    [SerializeField] private RemoveAdsWindow _removeAdsWindow;

    [SerializeField] private BottomNavigationPanel _bottomNavigationPanel;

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

        _bottomNavigationPanel.HomeRequested += OpenMainMenu;
        _bottomNavigationPanel.ZonesRequested += OpenZones;
        _bottomNavigationPanel.LeaderboardRequested += OpenLeaderboard;
    }

    private void OnDisable()
    {
        _mainMenuWindow.SettingsRequested -= OpenSettings;
        _mainMenuWindow.RemoveAdsRequested -= OpenRemoveAds;

        _settingsWindow.CloseRequested -= CloseSettings;
        _removeAdsWindow.CloseRequested -= CloseRemoveAds;

        _bottomNavigationPanel.HomeRequested -= OpenMainMenu;
        _bottomNavigationPanel.ZonesRequested -= OpenZones;
        _bottomNavigationPanel.LeaderboardRequested -= OpenLeaderboard;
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

    private void OpenMainMenu()
    {
        ShowScreen(_mainMenuWindow);
    }

    private void OpenZones()
    {
        ShowScreen(_zonesWindow);
    }

    private void OpenLeaderboard()
    {
        ShowScreen(_leaderboardWindow);
    }

    private void ShowScreen(Window window)
    {
        _mainMenuWindow.Hide();
        _zonesWindow.Hide();
        _leaderboardWindow.Hide();

        window.Show();
    }
}