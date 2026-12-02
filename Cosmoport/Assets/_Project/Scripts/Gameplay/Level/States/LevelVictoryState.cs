public class LevelVictoryState : LevelFinishedState
{
    public LevelVictoryState(LevelTimer levelTimer, GameplayInputBlocker inputBlocker, ShipMovementBlocker movementBlocker) : 
        base(levelTimer, inputBlocker, movementBlocker) { }
}