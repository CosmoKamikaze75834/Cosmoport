using UnityEngine;
using Zenject;

public class LevelPreparingTest : ITickable
{
    private const float PreparationTime = 10f;
    private const float InitialLevelTime = 30f;

    private readonly LevelSession _levelSession;

    private float _remainingTime = PreparationTime;
    private bool _isCompleted;

    public LevelPreparingTest(LevelSession levelSession)
    {
        _levelSession = levelSession;
    }

    public void Tick()
    {
        if (_isCompleted)
            return;

        _remainingTime -= Time.unscaledDeltaTime;

        if (_remainingTime > 0)
            return;

        _isCompleted = true;

        _levelSession.StartLevel(InitialLevelTime);
    }
}