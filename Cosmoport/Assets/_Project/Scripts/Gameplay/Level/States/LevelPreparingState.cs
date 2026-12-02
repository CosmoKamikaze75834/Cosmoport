public class LevelPreparingState : State
{
    private readonly GameplayInputBlocker _inputBlocker;
    private readonly ShipMovementBlocker _movementBlocker;

    public LevelPreparingState(GameplayInputBlocker inputBlocker, ShipMovementBlocker movementBlocker)
    {
        _inputBlocker = inputBlocker;
        _movementBlocker = movementBlocker;
    }

    public override void Enter()
    {
        _inputBlocker.Block();
        _movementBlocker.Block();
    }
}