public class ObstacleOverlapValidator: IObjectOverlapValidator
{
    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;
    private readonly BoxOverlapChecker _boxOverlapChecker;
    private readonly ObjectPairChecker _pairOverlapChecker;

    public ObstacleOverlapValidator(BoxColliderGeometryCalculator boxGeometryCalculator, BoxOverlapChecker boxOverlapChecker, ObjectPairChecker pairOverlapChecker)
    {
        _boxGeometryCalculator = boxGeometryCalculator;
        _boxOverlapChecker = boxOverlapChecker;
        _pairOverlapChecker = pairOverlapChecker;
    }

    public bool Validate(LevelGenerationContext context)
    {
        return _pairOverlapChecker.HasMatchingPair(context.Obstacles, (first, second) => 
        HasOverlap(context.Template, first, second)) == false;
    }

    private bool HasOverlap(LevelTemplate template, ObstacleSpawnData firstObstacle, ObstacleSpawnData secondObstacle)
    {
        BoxColliderGeometry firstGeometry = _boxGeometryCalculator.Calculate(template, firstObstacle.Prefab.Collider, 
            firstObstacle.Prefab.transform, firstObstacle.Position, firstObstacle.Rotation);

        BoxColliderGeometry secondGeometry = _boxGeometryCalculator.Calculate(template, secondObstacle.Prefab.Collider, 
            secondObstacle.Prefab.transform, secondObstacle.Position, secondObstacle.Rotation);

        return _boxOverlapChecker.HasOverlap(firstGeometry, secondGeometry);
    }
}