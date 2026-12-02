public class LevelDefeatState : LevelFinishedState
{
    public LevelDefeatState(LevelTimer levelTimer, GameplayInputBlocker inputBlocker, ShipMovementBlocker movementBlocker) : 
        base(levelTimer, inputBlocker, movementBlocker) { }
}