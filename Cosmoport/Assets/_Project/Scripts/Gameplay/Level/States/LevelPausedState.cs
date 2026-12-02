public class LevelPausedState : State
{
    private readonly LevelTimer _levelTimer;
    private readonly GameplayInputBlocker _inputBlocker;
    private readonly ShipMovementBlocker _movementBlocker;

    public LevelPausedState(LevelTimer levelTimer, GameplayInputBlocker inputBlocker, ShipMovementBlocker movementBlocker)
    {
        _levelTimer = levelTimer;
        _inputBlocker = inputBlocker;
        _movementBlocker = movementBlocker;
    }

    public override void Enter()
    {
        _levelTimer.Pause();
        _inputBlocker.Block();
        _movementBlocker.Block();
    }
}