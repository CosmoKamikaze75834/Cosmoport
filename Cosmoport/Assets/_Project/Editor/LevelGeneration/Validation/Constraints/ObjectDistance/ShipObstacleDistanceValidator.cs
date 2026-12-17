public class ShipObstacleDistanceValidator : IObjectDistanceValidator
{
    private const float DistanceTolerance = 0.00001f;

    private readonly ObjectPairChecker _objectPairChecker;
    private readonly ObjectDistanceConfig _distanceConfig;
    private readonly ShipObstacleDistanceCalculator _distanceCalculator;

    public ShipObstacleDistanceValidator(ObjectPairChecker objectPairChecker, ObjectDistanceConfig distanceConfig, ShipObstacleDistanceCalculator distanceCalculator)
    {
        _objectPairChecker = objectPairChecker;
        _distanceConfig = distanceConfig;
        _distanceCalculator = distanceCalculator;
    }

    public bool Validate(LevelGenerationContext context)
    {
        return _objectPairChecker.HasMatchingPair(context.Ships, context.Obstacles, (ship, obstacle) => HasInsufficientDistance(context.Template, ship, obstacle)) == false;
    }

    private bool HasInsufficientDistance(LevelTemplate template, ShipSpawnData ship, ObstacleSpawnData obstacle)
    {
        float actualDistance = _distanceCalculator.Calculate(template, ship, obstacle);
        float minDistance = _distanceConfig.MinShipObstacleDistance;

        return actualDistance + DistanceTolerance < minDistance;
    }
}