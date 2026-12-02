using System;
using Zenject;

public class LevelDefeatChecker : IInitializable, IDisposable
{
    private const int NoRemainingShips = 0;

    private readonly ShipLandingTracker _landingTracker;
    private readonly LevelTimer _levelTimer;

    public event Action DefeatOccurred;

    public LevelDefeatChecker(ShipLandingTracker landingTracker, LevelTimer levelTimer)
    {
        _landingTracker = landingTracker;
        _levelTimer = levelTimer;
    }

    public void Initialize()
    {
        _levelTimer.TimeExpired += OnTimeExpired;
    }

    public void Dispose()
    {
        _levelTimer.TimeExpired -= OnTimeExpired;
    }

    private void OnTimeExpired()
    {
        if (_landingTracker.RemainingCount <= NoRemainingShips)
            return;

        DefeatOccurred?.Invoke();
    }
}