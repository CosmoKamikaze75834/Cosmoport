using System.Collections.Generic;

public class LandingPadObstacleDistanceValidator : IObjectDistanceValidator
{
    private const float DistanceTolerance = 0.00001f;

    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;
    private readonly ObjectPairChecker _objectPairChecker;
    private readonly BoxDistanceCalculator _distanceCalculator;
    private readonly ObjectDistanceConfig _distanceConfig;

    public LandingPadObstacleDistanceValidator(BoxColliderGeometryCalculator boxGeometryCalculator, ObjectPairChecker objectPairChecker, BoxDistanceCalculator distanceCalculator, ObjectDistanceConfig distanceConfig)
    {
        _boxGeometryCalculator = boxGeometryCalculator;
        _objectPairChecker = objectPairChecker;
        _distanceCalculator = distanceCalculator;
        _distanceConfig = distanceConfig;
    }

    public bool Validate(LevelGenerationContext context)
    {
        if (_boxGeometryCalculator.TryCalculateLandingPadGeometries(context, out List<BoxColliderGeometry> landingPadGeometries) == false)
            return false;

        List<BoxColliderGeometry> obstacleGeometries = _boxGeometryCalculator.CalculateObstacleGeometries(context);

        return _objectPairChecker.HasMatchingPair(landingPadGeometries, obstacleGeometries, HasInsufficientDistance) == false;
    }

    private bool HasInsufficientDistance(BoxColliderGeometry landingPadGeometry, BoxColliderGeometry obstacleGeometry)
    {
        float actualDistance = _distanceCalculator.Calculate(landingPadGeometry, obstacleGeometry);
        float minDistance = _distanceConfig.MinLandingPadObstacleDistance;

        return actualDistance + DistanceTolerance < minDistance;
    }
}