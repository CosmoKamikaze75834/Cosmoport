using UnityEngine;
using Zenject;

public class MenuNavigation : MonoBehaviour
{
    private const string StationSceneName = "StationScene";
    private const string LevelSceneName = "GameplayScene";

    [SerializeField] private MainMenuWindow _mainMenuWindow;
    [SerializeField] private SettingsWindow _settingsWindow;
    [SerializeField] private RemoveAdsWindow _removeAdsWindow;

    private SceneLoader _sceneLoader;

    private void OnEnable()
    {
        _mainMenuWindow.SettingsRequested += OpenSettings;
        _mainMenuWindow.RemoveAdsRequested += OpenRemoveAds;

        _settingsWindow.CloseRequested += CloseSettings;
        _removeAdsWindow.CloseRequested += CloseRemoveAds;

        _mainMenuWindow.StationRequested += OpenStation;

        _mainMenuWindow.LevelRequested += OpenLevel;
    }

    private void OnDisable()
    {
        _mainMenuWindow.SettingsRequested -= OpenSettings;
        _mainMenuWindow.RemoveAdsRequested -= OpenRemoveAds;

        _settingsWindow.CloseRequested -= CloseSettings;
        _removeAdsWindow.CloseRequested -= CloseRemoveAds;

        _mainMenuWindow.StationRequested -= OpenStation;

        _mainMenuWindow.LevelRequested -= OpenLevel;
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

    private void OpenStation()
    {
        StartCoroutine(_sceneLoader.LoadAsync(StationSceneName));
    }

    private void OpenLevel()
    {
        StartCoroutine(_sceneLoader.LoadAsync(LevelSceneName));
    }

    [Inject]
    private void Construct(SceneLoader sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }
}