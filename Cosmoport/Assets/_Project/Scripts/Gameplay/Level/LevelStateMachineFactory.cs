public class LevelStateMachineFactory
{
    public StateMachine<LevelStateType> Create(LevelTimer levelTimer, GameplayInputBlocker inputBlocker, ShipMovementBlocker movementBlocker)
    {
        StateMachine<LevelStateType> stateMachine = new StateMachine<LevelStateType>();

        stateMachine.AddState(LevelStateType.Preparing, new LevelPreparingState(inputBlocker, movementBlocker));
        stateMachine.AddState(LevelStateType.Playing, new LevelPlayingState(levelTimer, inputBlocker, movementBlocker));
        stateMachine.AddState(LevelStateType.Paused, new LevelPausedState(levelTimer, inputBlocker, movementBlocker));
        stateMachine.AddState(LevelStateType.Victory, new LevelVictoryState(levelTimer, inputBlocker, movementBlocker));
        stateMachine.AddState(LevelStateType.Defeat, new LevelDefeatState(levelTimer, inputBlocker, movementBlocker));

        return stateMachine;
    }
}