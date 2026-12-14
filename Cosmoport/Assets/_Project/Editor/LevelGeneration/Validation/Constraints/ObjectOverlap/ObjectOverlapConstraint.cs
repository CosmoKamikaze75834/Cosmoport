using System.Collections.Generic;

public class ObjectOverlapConstraint : ILevelGenerationConstraint
{
    private readonly IReadOnlyList<IObjectOverlapValidator> _validators;

    public ObjectOverlapConstraint(IReadOnlyList<IObjectOverlapValidator> validators)
    {
        _validators = validators;
    }

    public bool Validate(LevelGenerationContext context)
    {
        foreach (IObjectOverlapValidator validator in _validators)
        {
            if (validator.Validate(context) == false)
                return false;
        }

        return true;
    }
}