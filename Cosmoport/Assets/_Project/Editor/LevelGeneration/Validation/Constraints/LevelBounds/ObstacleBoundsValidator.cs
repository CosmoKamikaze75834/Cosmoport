using UnityEngine;

public class ObstacleBoundsValidator : ILevelBoundsValidator
{
    private readonly BoxBoundsValidator _boxBoundsValidator;

    public ObstacleBoundsValidator(BoxBoundsValidator boxBoundsValidator)
    {
        _boxBoundsValidator = boxBoundsValidator;
    }

    public bool Validate(LevelGenerationContext context)
    {
        foreach (ObstacleSpawnData obstacle in context.Obstacles)
        {
            if (ValidateObstacle(context.Template, obstacle) == false)
                return false;
        }

        return true;
    }

    private bool ValidateObstacle(LevelTemplate template, ObstacleSpawnData obstacle)
    {
        return _boxBoundsValidator.Validate(template, obstacle.Prefab.Collider, obstacle.Prefab.transform, obstacle.Position, obstacle.Rotation);
    }
}