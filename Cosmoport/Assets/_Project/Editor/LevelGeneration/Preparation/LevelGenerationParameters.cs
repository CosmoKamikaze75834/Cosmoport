//хранить конкретные параметры текущей попытки генерации
public class LevelGenerationParameters
{
    public int ShipCount { get; }
    public int ObstacleCount { get; }
    public bool HasTimeLimit { get; }
    public float TimeLimit { get; }

    public LevelGenerationParameters(int shipCount, int obstacleCount, bool hasTimeLimit, float timeLimit)
    {
        ShipCount = shipCount;
        ObstacleCount = obstacleCount;
        HasTimeLimit = hasTimeLimit;
        TimeLimit = timeLimit;
    }
}