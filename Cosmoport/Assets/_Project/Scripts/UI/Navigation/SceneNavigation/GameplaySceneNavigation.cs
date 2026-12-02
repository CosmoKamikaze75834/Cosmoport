using UnityEngine;
using Zenject;

public class GameplaySceneNavigation : MonoBehaviour
{
    private const string MainMenuSceneName = "MainMenuScene";

    [SerializeField] private PauseWindow _pauseWindow;
    [SerializeField] private DefeatWindow _defeatWindow;
    [SerializeField] private VictoryWindow _victoryWindow;

    private SceneLoader _sceneLoader;

    private void OnEnable()
    {
        _pauseWindow.RestartRequested += RestartLevel;
        _defeatWindow.RestartRequested += RestartLevel;

        _pauseWindow.MainMenuRequested += OpenMainMenu;
        _defeatWindow.MainMenuRequested += OpenMainMenu;
        _victoryWindow.MainMenuRequested += OpenMainMenu;
    }

    private void OnDisable()
    {
        _pauseWindow.RestartRequested -= RestartLevel;
        _defeatWindow.RestartRequested -= RestartLevel;

        _pauseWindow.MainMenuRequested -= OpenMainMenu;
        _defeatWindow.MainMenuRequested -= OpenMainMenu;
        _victoryWindow.MainMenuRequested -= OpenMainMenu;
    }

    private void RestartLevel()
    {
        _sceneLoader.ReloadCurrentScene();
    }

    private void OpenMainMenu()
    {
        StartCoroutine(_sceneLoader.LoadAsync(MainMenuSceneName));
    }

    [Inject]
    private void Construct(SceneLoader sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }
}