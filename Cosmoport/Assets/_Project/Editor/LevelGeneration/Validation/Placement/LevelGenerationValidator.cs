using System.Collections.Generic;

public class LevelGenerationValidator 
{
    private readonly IReadOnlyList<ILevelGenerationConstraint> _constraints;

    public LevelGenerationValidator(IReadOnlyList<ILevelGenerationConstraint> constraints)
    {
        _constraints = constraints;
    }

    public bool Validate(LevelGenerationContext context)
    {
        foreach (ILevelGenerationConstraint constraint in _constraints)
        {
            if (constraint.Validate(context) == false)
                return false;
        }

        return true;
    }
}