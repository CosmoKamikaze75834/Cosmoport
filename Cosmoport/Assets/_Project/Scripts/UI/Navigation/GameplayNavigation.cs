using UnityEngine;
using Zenject;

public class GameplayNavigation : MonoBehaviour
{
    [SerializeField] private PauseWindow _pauseWindow;
    [SerializeField] private VictoryWindow _victoryWindow;
    [SerializeField] private DefeatWindow _defeatWindow;

    private LevelSession _levelSession;

    private void Start()
    {
        _pauseWindow.Hide();
        _victoryWindow.Hide();
        _defeatWindow.Hide();

        _levelSession.StateChanged += OnLevelStateChanged;
    }

    private void OnEnable()
    {
        _pauseWindow.PauseRequested += OpenPause;
        _pauseWindow.CloseRequested += ClosePause;
    }

    private void OnDisable()
    {
        _pauseWindow.PauseRequested -= OpenPause;
        _pauseWindow.CloseRequested -= ClosePause;
    }

    private void OnDestroy()
    {
        _levelSession.StateChanged -= OnLevelStateChanged;
    }

    private void OpenPause()
    {
        if (_levelSession.Pause())
            _pauseWindow.Show();
    }

    private void ClosePause()
    {
        if (_levelSession.Resume())
            _pauseWindow.Hide();
    }

    private void OnLevelStateChanged(LevelStateType stateType)
    {
        if (stateType == LevelStateType.Victory)
            _victoryWindow.Show();

        if (stateType == LevelStateType.Defeat)
            _defeatWindow.Show();
    }

    [Inject]
    public void Construct(LevelSession levelSession)
    {
        _levelSession = levelSession;
    }
}