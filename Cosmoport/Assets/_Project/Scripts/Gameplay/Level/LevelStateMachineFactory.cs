using Zenject;

public class LevelStateMachineFactory
{
    private readonly GameplayInputBlocker _inputBlocker;
    private readonly ShipMovementBlocker _shipMovementBlocker;

    [Inject]
    public LevelStateMachineFactory(GameplayInputBlocker inputBlocker, ShipMovementBlocker shipMovementBlocker)
    {
        _inputBlocker = inputBlocker;
        _shipMovementBlocker = shipMovementBlocker;
    }

    public StateMachine<LevelStateType> Create(LevelTimer levelTimer)
    {
        StateMachine<LevelStateType> stateMachine = new StateMachine<LevelStateType>();

        stateMachine.AddState(LevelStateType.Preparing, new LevelPreparingState(_inputBlocker, _shipMovementBlocker));
        stateMachine.AddState(LevelStateType.Playing, new LevelPlayingState(levelTimer, _inputBlocker, _shipMovementBlocker));
        stateMachine.AddState(LevelStateType.Paused, new LevelPausedState(levelTimer, _inputBlocker, _shipMovementBlocker));
        stateMachine.AddState(LevelStateType.Victory, new LevelVictoryState(levelTimer, _inputBlocker, _shipMovementBlocker));
        stateMachine.AddState(LevelStateType.Defeat, new LevelDefeatState(levelTimer, _inputBlocker, _shipMovementBlocker));

        return stateMachine;
    }
}