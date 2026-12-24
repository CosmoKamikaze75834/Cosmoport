using UnityEngine;

public class LevelObjectCountCalculator
{
    private const int MaxCountDeviation = 1;
    private const int ExclusiveUpperBoundOffset = 1;
    private const float MinProgressionFactor = 0f;
    private const float MaxProgressionFactor = 1f;

    public int CalculateObjectCount(Vector2Int countRange, float progressionFactor)
    {
        int baseCount = CalculateBaseCount(countRange, progressionFactor);

        if (!CanDeviate(progressionFactor))
            return baseCount;

        return ApplyRandomDeviation(baseCount, countRange);
    }

    public int CalculateMaximumCount(Vector2Int countRange, float progressionFactor)
    {
        int baseCount = CalculateBaseCount(countRange, progressionFactor);

        if (!CanDeviate(progressionFactor) || baseCount >= countRange.y)
            return baseCount;

        return Mathf.Min(baseCount + MaxCountDeviation, countRange.y);
    }

    private bool CanDeviate(float progressionFactor)
    {
        return progressionFactor != MinProgressionFactor && progressionFactor != MaxProgressionFactor;
    }

    private int CalculateBaseCount(Vector2Int countRange, float progressionFactor)
    {
        float objectCount = Mathf.Lerp(countRange.x, countRange.y, progressionFactor);

        return Mathf.RoundToInt(objectCount);
    }

    private int ApplyRandomDeviation(int baseCount, Vector2Int countRange)
    {
        int deviation = Random.Range(-MaxCountDeviation, MaxCountDeviation + ExclusiveUpperBoundOffset);
        int finalCount = baseCount + deviation;

        return Mathf.Clamp(finalCount, countRange.x, countRange.y);
    }
}