using System;
using Zenject;

public class LevelVictoryChecker : IInitializable, IDisposable
{
    private readonly ShipLandingTracker _landingTracker;
    private readonly LevelTimer _levelTimer;

    public event Action VictoryAchieved;

    public LevelVictoryChecker(ShipLandingTracker landingTracker, LevelTimer levelTimer)
    {
        _landingTracker = landingTracker;
        _levelTimer = levelTimer;
    }

    public void Initialize()
    {
        _landingTracker.AllShipsLanded += OnAllShipsLanded;
    }

    public void Dispose()
    {
        _landingTracker.AllShipsLanded -= OnAllShipsLanded;
    }

    private void OnAllShipsLanded()
    {
        if (_levelTimer.RemainingTime <= 0f)
            return;

        VictoryAchieved?.Invoke();
    }
}