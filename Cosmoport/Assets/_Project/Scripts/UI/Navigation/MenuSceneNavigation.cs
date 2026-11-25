using UnityEngine;
using Zenject;

public class MenuSceneNavigation : MonoBehaviour
{
    private const string StationSceneName = "StationScene";
    private const string LevelSceneName = "GameplayScene";

    [SerializeField] private MainMenuWindow _mainMenuWindow;
    [SerializeField] private ZonesWindow _zonesWindow;

    private SceneLoader _sceneLoader;

    private void OnEnable()
    {
        _mainMenuWindow.StationRequested += OpenStation;
        _mainMenuWindow.LevelRequested += OpenLevel;

        _zonesWindow.StationRequested += OpenStation;
    }

    private void OnDisable()
    {
        _mainMenuWindow.StationRequested -= OpenStation;
        _mainMenuWindow.LevelRequested -= OpenLevel;

        _zonesWindow.StationRequested -= OpenStation;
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