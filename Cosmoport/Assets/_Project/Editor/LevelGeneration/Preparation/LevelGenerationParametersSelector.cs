using System;
using UnityEngine;

//он должен получать настройки из LevelGenerationConfig и
//определять конкретные значения для текущей попытки генерации.
public class LevelGenerationParametersSelector
{
    private const int FirstLevelIndex = 0;
    private const int LevelNotFoundIndex = -1;
    private const int SingleLevelCount = 1;
    private const int LastIndexOffset = 1;
    private const float MinProgressionFactor = 0f;

    private readonly LevelObjectCountCalculator _objectCountCalculator;

    public LevelGenerationParametersSelector(LevelObjectCountCalculator objectCountCalculator)
    {
        _objectCountCalculator = objectCountCalculator;
    }

    public LevelGenerationParameters Select(LevelGenerationConfig config, int levelNumber)
    {
        int levelIndex = GetLevelIndex(config, levelNumber);
        float progressionFactor = GetProgressionFactor(config, levelIndex);
        int shipCount = SelectShipCount(config, progressionFactor);
        int obstacleCount = SelectObstacleCount(config, progressionFactor);

        return new LevelGenerationParameters(shipCount, obstacleCount, config.HasTimeLimit, config.TimeLimit);
    }

    private int GetLevelIndex(LevelGenerationConfig config, int levelNumber)
    {
        for (int i = FirstLevelIndex; i < config.LevelNumbers.Count; i++)
        {
            if (config.LevelNumbers[i] == levelNumber)
                return i;
        }

        return LevelNotFoundIndex;
    }

    private float GetProgressionFactor(LevelGenerationConfig config, int levelIndex)
    {
        if (levelIndex < FirstLevelIndex || levelIndex >= config.LevelNumbers.Count)
            throw new ArgumentOutOfRangeException(nameof(levelIndex));

        if (config.LevelNumbers.Count == SingleLevelCount)
            return MinProgressionFactor;

        return Mathf.InverseLerp(FirstLevelIndex, config.LevelNumbers.Count - LastIndexOffset, levelIndex);
    }

    private int SelectShipCount(LevelGenerationConfig config, float progressionFactor)
    {
        return _objectCountCalculator.CalculateObjectCount(config.ShipCountRange, progressionFactor);
    }

    private int SelectObstacleCount(LevelGenerationConfig config, float progressionFactor)
    {
        return _objectCountCalculator.CalculateObjectCount(config.ObstacleCountRange, progressionFactor);
    }
}