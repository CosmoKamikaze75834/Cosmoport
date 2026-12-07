using System;
using UnityEngine;
using Zenject;

public class LevelTimer : ITickable
{
    private const float MinRemainingTime = 0f;
    private const float MinTimeValue = 0f;

    private float _initialTime; 
    private float _remainingTime;

    private LevelTimerState _state = LevelTimerState.NotStarted;

    public float InitialTime => _initialTime;
    public float RemainingTime => _remainingTime;
    public LevelTimerState State => _state;

    public event Action<float> TimeChanged;
    public event Action TimeExpired;

    public void Tick()
    {
        if (_state != LevelTimerState.Running)
            return;

        _remainingTime = Mathf.Max(MinRemainingTime, _remainingTime - Time.deltaTime);

        if (_remainingTime <= MinRemainingTime)
            _state = LevelTimerState.Expired;

        TimeChanged?.Invoke(_remainingTime);

        if (_state == LevelTimerState.Expired)
            TimeExpired?.Invoke();
    }

    public void Start(float initialTime)
    {
        if (initialTime <= MinTimeValue)
            throw new ArgumentOutOfRangeException(nameof(initialTime));

        _initialTime = initialTime;
        _remainingTime = _initialTime;

        _state = LevelTimerState.Running;

        TimeChanged?.Invoke(_remainingTime);
    }

    public void Pause()
    {
        if (_state != LevelTimerState.Running)
            return;

        _state = LevelTimerState.Paused;
    }

    public void Resume()
    {
        if (_state != LevelTimerState.Paused)
            return;

        _state = LevelTimerState.Running;
    }

    public void Stop()
    {
        if (_state != LevelTimerState.Running && _state != LevelTimerState.Paused)
            return;

        _state = LevelTimerState.Stopped;
    }

    public void AddTime(float seconds)
    {
        if (_state != LevelTimerState.Running)
            return;

        if (seconds <= MinTimeValue)
            throw new ArgumentOutOfRangeException(nameof(seconds));

        _remainingTime += seconds;

        TimeChanged?.Invoke(_remainingTime);
    }
}