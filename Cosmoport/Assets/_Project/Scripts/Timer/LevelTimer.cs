using System;
using UnityEngine;
using Zenject;

public class LevelTimer : ITickable
{
    private float _initialTime; //начальное время уровня, например 120 секунд.
    private float _remainingTime;//текущее оставшееся время.

    private LevelTimerState _state = LevelTimerState.NotStarted;

    public float InitialTime => _initialTime;
    public float RemainingTime => _remainingTime;
    public LevelTimerState State => _state;

    public event Action<float> TimeChanged;
    public event Action TimeExpired;//время истекло

    //обратный отчёт
    public void Tick()
    {
        if (_state != LevelTimerState.Running)
            return;

        _remainingTime = Mathf.Max(0f, _remainingTime - Time.deltaTime);

        if (_remainingTime <= 0f)
            _state = LevelTimerState.Expired;

        TimeChanged?.Invoke(_remainingTime);

        if (_state == LevelTimerState.Expired)
            TimeExpired?.Invoke();
    }

    //	Запуск таймера
    public void Start(float initialTime)
    {
        if (initialTime <= 0f)
            throw new ArgumentOutOfRangeException(nameof(initialTime));

        _initialTime = initialTime;
        _remainingTime = _initialTime;

        _state = LevelTimerState.Running;

        TimeChanged?.Invoke(_remainingTime);
    }

    //Приостановка обратного отсчёта
    public void Pause()
    {
        if (_state != LevelTimerState.Running)
            return;

        _state = LevelTimerState.Paused;
    }

    //Возобновление обратного отсчёта
    public void Resume()
    {
        if (_state != LevelTimerState.Paused)
            return;

        _state = LevelTimerState.Running;
    }

    //Остановка таймера
    public void Stop()
    {
        if (_state != LevelTimerState.Running && _state != LevelTimerState.Paused)
            return;

        _state = LevelTimerState.Stopped;
    }

    //Добавление дополнительного времениы
    public void AddTime(float seconds)
    {
        if (_state != LevelTimerState.Running)
            return;

        if (seconds <= 0f)
            throw new ArgumentOutOfRangeException(nameof(seconds));

        _remainingTime += seconds;

        TimeChanged?.Invoke(_remainingTime);
    }
}