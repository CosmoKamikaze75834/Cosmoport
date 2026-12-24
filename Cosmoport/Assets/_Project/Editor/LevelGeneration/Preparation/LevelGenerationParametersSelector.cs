using System;
using UnityEngine;

public class LevelGenerationParametersSelector
{
    private const int FirstLevelIndex = 0;
    private const int SingleLevelCount = 1;
    private const int LastIndexOffset = 1;
    private const float MinProgressionFactor = 0f;

    private readonly LevelObjectCountCalculator _objectCountCalculator;

    public LevelGenerationParametersSelector(LevelObjectCountCalculator objectCountCalculator)
    {
        _objectCountCalculator = objectCountCalculator;
    }

    public LevelGenerationParameters SelectByIndex(LevelGenerationConfig config, int levelIndex)
    {
        float progressionFactor = GetProgressionFactor(config, levelIndex);
        int shipCount = _objectCountCalculator.CalculateObjectCount(config.ShipCountRange, progressionFactor);
        int obstacleCount = _objectCountCalculator.CalculateObjectCount(config.ObstacleCountRange, progressionFactor);

        return new LevelGenerationParameters(shipCount, obstacleCount, config.HasTimeLimit, config.TimeLimit);
    }

    public int GetMaximumCount(LevelGenerationConfig config, int levelIndex, Vector2Int countRange)
    {
        float progressionFactor = GetProgressionFactor(config, levelIndex);
        return _objectCountCalculator.CalculateMaximumCount(countRange, progressionFactor);
    }

    private float GetProgressionFactor(LevelGenerationConfig config, int levelIndex)
    {
        if (levelIndex < FirstLevelIndex || levelIndex >= config.LevelNumbers.Count)
            throw new ArgumentOutOfRangeException(nameof(levelIndex));

        if (config.LevelNumbers.Count == SingleLevelCount)
            return MinProgressionFactor;

        return Mathf.InverseLerp(FirstLevelIndex, config.LevelNumbers.Count - LastIndexOffset, levelIndex);
    }
}