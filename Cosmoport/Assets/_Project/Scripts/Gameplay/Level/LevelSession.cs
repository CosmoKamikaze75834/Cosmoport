using System;
using UnityEngine;
using Zenject;

public class LevelSession : IInitializable, IDisposable
{
    private readonly LevelTimer _levelTimer;
    private readonly LevelStateMachineFactory _stateMachineFactory;

    private readonly GameplayInputBlocker _inputBlocker;
    private readonly ShipMovementBlocker _shipMovementBlocker;
    private readonly LevelVictoryChecker _victoryChecker;
    private readonly LevelDefeatChecker _defeatChecker;

    private StateMachine<LevelStateType> _stateMachine;

    public event Action <LevelStateType> StateChanged;

    [Inject]
    public LevelSession(LevelTimer levelTimer, LevelStateMachineFactory stateMachineFactory, GameplayInputBlocker inputBlocker, 
        ShipMovementBlocker shipMovementBlocker, LevelVictoryChecker victoryChecker, LevelDefeatChecker defeatChecker)
    {
        _levelTimer = levelTimer;
        _stateMachineFactory = stateMachineFactory;
        _inputBlocker = inputBlocker;
        _shipMovementBlocker = shipMovementBlocker;
        _victoryChecker = victoryChecker;
        _defeatChecker = defeatChecker;
    }

    public void Initialize()
    {
        _stateMachine = _stateMachineFactory.Create(_levelTimer, _inputBlocker, _shipMovementBlocker);
        ChangeState(LevelStateType.Preparing);

        _victoryChecker.VictoryAchieved += OnVictoryAchieved;
        _defeatChecker.DefeatOccurred += OnDefeatOccurred;
    }

    public void Dispose()
    {
        _victoryChecker.VictoryAchieved -= OnVictoryAchieved;
        _defeatChecker.DefeatOccurred -= OnDefeatOccurred;
    }

    // запускаем уровень
    public bool StartLevel(float initialTime)
    {
        if (!_stateMachine.IsCurrentState(LevelStateType.Preparing))
            return false;

        _levelTimer.Start(initialTime);

        ChangeState(LevelStateType.Playing);

        return true;
    }

    public bool Pause()
    {
        if (!_stateMachine.IsCurrentState(LevelStateType.Playing))
            return false;

        ChangeState(LevelStateType.Paused);

        return true;
    }

    public bool Resume()
    {
        if (!_stateMachine.IsCurrentState(LevelStateType.Paused))
            return false;

        ChangeState(LevelStateType.Playing);

        return true;
    }

    private void OnVictoryAchieved()
    {
        if (!_stateMachine.IsCurrentState(LevelStateType.Playing))
            return;

        ChangeState(LevelStateType.Victory);
    }

    private void OnDefeatOccurred()
    {
        if (!_stateMachine.IsCurrentState(LevelStateType.Playing))
            return;

        ChangeState(LevelStateType.Defeat);
    }

    private void ChangeState(LevelStateType stateType)
    {
        _stateMachine.ChangeState(stateType);

        StateChanged?.Invoke(stateType);
    }
}