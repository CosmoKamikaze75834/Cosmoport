using System;
using Zenject;

public class LevelSession : IInitializable, IDisposable
{
    private readonly LevelTimer _levelTimer;
    private readonly LevelStateMachineFactory _stateMachineFactory;

    private readonly LevelVictoryChecker _victoryChecker;
    private readonly LevelDefeatChecker _defeatChecker;

    private StateMachine<LevelStateType> _stateMachine;

    public event Action<LevelStateType> StateChanged;

    [Inject]
    public LevelSession(LevelTimer levelTimer, LevelStateMachineFactory stateMachineFactory, 
        LevelVictoryChecker victoryChecker, LevelDefeatChecker defeatChecker)
    {
        _levelTimer = levelTimer;
        _stateMachineFactory = stateMachineFactory;
        _victoryChecker = victoryChecker;
        _defeatChecker = defeatChecker;
    }

    public void Initialize()
    {
        _stateMachine = _stateMachineFactory.Create(_levelTimer);
        ChangeState(LevelStateType.Preparing);

        _victoryChecker.VictoryAchieved += OnVictoryAchieved;
        _defeatChecker.DefeatOccurred += OnDefeatOccurred;
    }

    public void Dispose()
    {
        _victoryChecker.VictoryAchieved -= OnVictoryAchieved;
        _defeatChecker.DefeatOccurred -= OnDefeatOccurred;
    }

    public bool StartLevel(float initialTime)
    {
        if (_stateMachine.IsCurrentState(LevelStateType.Preparing) == false)
            return false;

        _levelTimer.Start(initialTime);

        ChangeState(LevelStateType.Playing);

        return true;
    }

    public bool Pause()
    {
        if (_stateMachine.IsCurrentState(LevelStateType.Playing) == false)
            return false;

        ChangeState(LevelStateType.Paused);

        return true;
    }

    public bool Resume()
    {
        if (_stateMachine.IsCurrentState(LevelStateType.Paused) == false)
            return false;

        ChangeState(LevelStateType.Playing);

        return true;
    }

    private void OnVictoryAchieved()
    {
        if (_stateMachine.IsCurrentState(LevelStateType.Playing) == false)
            return;

        ChangeState(LevelStateType.Victory);
    }

    private void OnDefeatOccurred()
    {
        if (_stateMachine.IsCurrentState(LevelStateType.Playing) == false)
            return;

        ChangeState(LevelStateType.Defeat);
    }

    private void ChangeState(LevelStateType stateType)
    {
        _stateMachine.ChangeState(stateType);

        StateChanged?.Invoke(stateType);
    }
}