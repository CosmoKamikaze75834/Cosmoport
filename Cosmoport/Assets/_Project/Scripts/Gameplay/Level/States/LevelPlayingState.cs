public class LevelPlayingState : IState
{
    private readonly LevelTimer _levelTimer;

    public LevelPlayingState(LevelTimer levelTimer)
    {
        _levelTimer = levelTimer;
    }

    public void Enter()
    {
        _levelTimer.Resume();
    }

    public void Update()
    {

    }

    public void Exit()
    {

    }
}