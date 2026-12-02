using UnityEngine;
using Zenject;

public class GameplaySceneNavigation : MonoBehaviour
{
    [SerializeField] private PauseWindow _pauseWindow;
    [SerializeField] private DefeatWindow _defeatWindow;

    private SceneLoader _sceneLoader;

    private void OnEnable()
    {
        _pauseWindow.RestartRequested += RestartLevel;
        _defeatWindow.RestartRequested += RestartLevel;
    }

    private void OnDisable()
    {
        _pauseWindow.RestartRequested -= RestartLevel;
        _defeatWindow.RestartRequested -= RestartLevel;
    }

    private void RestartLevel()
    {
        _sceneLoader.ReloadCurrentScene();
    }

    [Inject]
    private void Construct(SceneLoader sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }
}