public class LevelPausedState : IState
{
    private readonly LevelTimer _levelTimer;

    public LevelPausedState(LevelTimer levelTimer)
    {
        _levelTimer = levelTimer;
    }

    public void Enter()
    {
        _levelTimer.Pause();
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}