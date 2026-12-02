public class LevelPlayingState : State
{
    private readonly LevelTimer _levelTimer;
    private readonly GameplayInputBlocker _inputBlocker;
    private readonly ShipMovementBlocker _movementBlocker;

    public LevelPlayingState(LevelTimer levelTimer, GameplayInputBlocker inputBlocker, ShipMovementBlocker movementBlocker)
    {
        _levelTimer = levelTimer;
        _inputBlocker = inputBlocker;
        _movementBlocker = movementBlocker;
    }

    public override void Enter()
    {
        _levelTimer.Resume();
        _inputBlocker.Unblock();
        _movementBlocker.Unblock();
    }
}