using System;
using UnityEngine;
using Zenject;

public class GameplayLifecycleReporter : IInitializable, IDisposable
{
    private readonly LevelSession _levelSession;
    private readonly IGameplayLifecycle _gameplayLifecycle;

    private bool _isGameplayActive;

    public GameplayLifecycleReporter(LevelSession levelSession, IGameplayLifecycle gameplayLifecycle)
    {
        _levelSession = levelSession;
        _gameplayLifecycle = gameplayLifecycle;
    }

    public void Initialize()
    {
        _levelSession.StateChanged += OnLevelStateChanged;
    }

    public void Dispose()
    {
        _levelSession.StateChanged -= OnLevelStateChanged;

        SetGameplayActive(false);
    }

    private void OnLevelStateChanged(LevelStateType stateType)
    {
        SetGameplayActive(stateType == LevelStateType.Playing);
    }

    private void SetGameplayActive(bool isActive)
    {
        if (_isGameplayActive == isActive)
            return;

        if (isActive)
            _gameplayLifecycle.StartGameplay();
        else
            _gameplayLifecycle.StopGameplay();

        _isGameplayActive = isActive;
    }
}