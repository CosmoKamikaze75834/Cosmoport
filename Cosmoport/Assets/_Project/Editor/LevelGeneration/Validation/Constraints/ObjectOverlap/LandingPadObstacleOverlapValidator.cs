using System.Collections.Generic;

public class LandingPadObstacleOverlapValidator : IObjectOverlapValidator
{
    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;
    private readonly BoxOverlapChecker _boxOverlapChecker;
    private readonly ObjectPairChecker _objectPairChecker;

    public LandingPadObstacleOverlapValidator(BoxColliderGeometryCalculator boxGeometryCalculator, BoxOverlapChecker boxOverlapChecker, ObjectPairChecker objectPairChecker)
    {
        _boxGeometryCalculator = boxGeometryCalculator;
        _boxOverlapChecker = boxOverlapChecker;
        _objectPairChecker = objectPairChecker;
    }

    public bool Validate(LevelGenerationContext context)
    {
        if (_boxGeometryCalculator.TryCalculateLandingPadGeometries(context, out List<BoxColliderGeometry> landingPadGeometries) == false)
            return false;

        List<BoxColliderGeometry> obstacleGeometries = _boxGeometryCalculator.CalculateObstacleGeometries(context);

        return _objectPairChecker.HasMatchingPair(landingPadGeometries, obstacleGeometries, _boxOverlapChecker.HasOverlap) == false;
    }
}