public class LevelStateMachineFactory
{
    public StateMachine<LevelStateType> Create(LevelTimer levelTimer)
    {
        StateMachine<LevelStateType> stateMachine = new StateMachine<LevelStateType>();

        stateMachine.AddState(LevelStateType.Playing, new LevelPlayingState(levelTimer));
        stateMachine.AddState(LevelStateType.Paused, new LevelPausedState(levelTimer));

        return stateMachine;
    }
}