using Zenject;

//Управление жизненным циклом уровня и запросы на переходы между состояниями
public class LevelSession : IInitializable
{
    private readonly LevelTimer _levelTimer;
    private readonly LevelStateMachineFactory _stateMachineFactory;

    private StateMachine<LevelStateType> _stateMachine;

    [Inject]
    public LevelSession(LevelTimer levelTimer, LevelStateMachineFactory stateMachineFactory)
    {
        _levelTimer = levelTimer;
        _stateMachineFactory = stateMachineFactory;
    }

    public void Initialize()
    {
        _stateMachine = _stateMachineFactory.Create(_levelTimer);
        ChangeState(LevelStateType.Playing);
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

    private void ChangeState(LevelStateType stateType)
    {
        _stateMachine.ChangeState(stateType);
    }
}