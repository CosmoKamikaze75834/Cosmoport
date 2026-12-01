using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LevelTimerTest : IInitializable, IDisposable
{
    private const float TestDuration = 65f;

    private readonly LevelTimer _levelTimer;

    private int _lastDisplayedSecond = -1;

    [Inject]
    public LevelTimerTest(LevelTimer levelTimer)
    {
        _levelTimer = levelTimer;
    }

    public void Initialize()
    {
        _levelTimer.TimeChanged += OnTimeChanged;
        _levelTimer.TimeExpired += OnTimeExpired;

        _levelTimer.Start(TestDuration);
    }

    public void Dispose()
    {
        _levelTimer.TimeChanged -= OnTimeChanged;
        _levelTimer.TimeExpired -= OnTimeExpired;
    }

    private void OnTimeChanged(float remainingTime)
    {
        int seconds = Mathf.CeilToInt(remainingTime);

        if (seconds == _lastDisplayedSecond)
            return;

        _lastDisplayedSecond = seconds;

        Debug.Log($"[LevelTimerTest] Remaining time: {seconds}");
    }

    private void OnTimeExpired()
    {
        Debug.Log("[LevelTimerTest] Time expired!");
    }
}
