using System.Collections.Generic;

public class LevelBoundsConstraint : ILevelGenerationConstraint
{
    private readonly IReadOnlyList<ILevelBoundsValidator> _validators;

    public LevelBoundsConstraint(IReadOnlyList<ILevelBoundsValidator> validators)
    {
        _validators = validators;
    }

    public bool Validate(LevelGenerationContext context)
    {
        foreach (ILevelBoundsValidator validator in _validators)
        {
            if (validator.Validate(context) == false)
                return false;
        }

        return true;
    }
}