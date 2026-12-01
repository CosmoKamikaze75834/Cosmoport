using Zenject;

//отвечает за применение бустера на текущем уровне
public class TimeBooster
{
    private const float AdditionalTime = 10f;

    private readonly LevelTimer _levelTimer;
    private readonly BoosterInventory _boosterInventory;

    public bool TryUseBooster()
    {
        if (_levelTimer.State != LevelTimerState.Running)
            return false;

        if (!_boosterInventory.TryConsumeBooster())
            return false;

        _levelTimer.AddTime(AdditionalTime);

        return true;
    }

    [Inject]
    public TimeBooster(LevelTimer levelTimer, BoosterInventory boosterInventory)
    {
        _levelTimer = levelTimer;
        _boosterInventory = boosterInventory;
    }
}