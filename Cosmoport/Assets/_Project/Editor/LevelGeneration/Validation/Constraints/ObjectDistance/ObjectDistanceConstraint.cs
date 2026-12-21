using System.Collections.Generic;

//координирет две проверки минимального расстояния
public class ObjectDistanceConstraint : ILevelGenerationConstraint
{
    private readonly IReadOnlyList<IObjectDistanceValidator> _validators;

    public ObjectDistanceConstraint(IReadOnlyList<IObjectDistanceValidator> validators)
    {
        _validators = validators;
    }

    public bool Validate(LevelGenerationContext context)
    {
        foreach (IObjectDistanceValidator validator in _validators)
        {
            if (validator.Validate(context) == false)
                return false;
        }

        return true;
    }
}