using UnityEngine;
using Zenject;

public class GameplayNavigation : MonoBehaviour
{
    [SerializeField] private PauseWindow _pauseWindow;

    private LevelSession _levelSession;

    private void Start()
    {
        _pauseWindow.Hide();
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

    [Inject]
    public void Construct(LevelSession levelSession)
    {
        _levelSession = levelSession;
    }
}