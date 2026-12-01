using System;
using UnityEngine;
using Zenject;

public class LevelTimerPresenter : IInitializable, IDisposable
{
    private const int SecondsPerMinute = 60;

    private readonly LevelTimer _levelTimer;
    private readonly LevelTimerView _levelTimerView;

    private int _lastDisplayedSecond = -1;

    [Inject]
    public LevelTimerPresenter(LevelTimer levelTimer, LevelTimerView levelTimerView)
    {
        _levelTimer = levelTimer;
        _levelTimerView = levelTimerView;
    }

    public void Initialize()
    {
        _levelTimer.TimeChanged += OnTimeChanged;

        OnTimeChanged(_levelTimer.RemainingTime);
    }

    public void Dispose()
    {
        _levelTimer.TimeChanged -= OnTimeChanged;
    }

    private void OnTimeChanged(float remainingTime)
    {
        int totalSeconds = Mathf.CeilToInt(remainingTime);

        if (totalSeconds == _lastDisplayedSecond)
            return;

        _lastDisplayedSecond = totalSeconds;

        int minutes = totalSeconds / SecondsPerMinute;
        int seconds = totalSeconds % SecondsPerMinute;

        _levelTimerView.SetTime($"{minutes:00}:{seconds:00}");
    }
}