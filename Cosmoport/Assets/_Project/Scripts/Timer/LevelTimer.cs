using System;
using UnityEngine;
using Zenject;

public class LevelTimer : ITickable
{
    private float _initialTime; //начальное время уровня, например 120 секунд.
    private float _remainingTime;//текущее оставшееся время.
    private bool _isRunning;

    public float InitialTime => _initialTime;
    public float RemainingTime => _remainingTime;

    public event Action<float> TimeChanged;
    public event Action TimeExpired;//время истекло

    //обратный отчёт
    public void Tick()
    {
        if (_isRunning == false) 
            return;

        _remainingTime = Mathf.Max(0f, _remainingTime - Time.deltaTime);

        TimeChanged?.Invoke(_remainingTime);

        if (_remainingTime <= 0f)
        {
            _isRunning = false;
            TimeExpired?.Invoke();
        }
    }

    //	Запуск таймера
    public void Start(float initialTime)
    {
        if (initialTime <= 0f)
            throw new ArgumentOutOfRangeException(nameof(initialTime));

        _initialTime = initialTime;
        _remainingTime = _initialTime;

        _isRunning = true;

        TimeChanged?.Invoke(_remainingTime);
    }

    //Приостановка обратного отсчёта
    public void Pause()
    {

    }

    //Возобновление обратного отсчёта
    public void Resume()
    {

    }

    //Остановка таймера
    public void Stop()
    {

    }

    //Добавление дополнительного времениы
    public void AddTime(float seconds)
    {

    }
}