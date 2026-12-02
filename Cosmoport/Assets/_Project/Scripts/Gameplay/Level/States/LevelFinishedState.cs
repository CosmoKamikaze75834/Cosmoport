public class LevelFinishedState : State
{
    private readonly LevelTimer _levelTimer;
    private readonly GameplayInputBlocker _inputBlocker;
    private readonly ShipMovementBlocker _movementBlocker;

    protected LevelFinishedState(LevelTimer levelTimer, GameplayInputBlocker inputBlocker, ShipMovementBlocker movementBlocker)
    {
        _levelTimer = levelTimer;
        _inputBlocker = inputBlocker;
        _movementBlocker = movementBlocker;
    }

    public override void Enter()
    {
        _levelTimer.Stop();
        _inputBlocker.Block();
        _movementBlocker.Block();
    }
}