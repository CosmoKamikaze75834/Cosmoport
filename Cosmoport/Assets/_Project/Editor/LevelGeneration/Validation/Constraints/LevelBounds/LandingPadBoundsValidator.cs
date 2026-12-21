public class LandingPadBoundsValidator : ILevelBoundsValidator
{
    private readonly BoxBoundsValidator _boxBoundsValidator;
    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;

    public LandingPadBoundsValidator(BoxBoundsValidator boxBoundsValidator, BoxColliderGeometryCalculator boxGeometryCalculator)
    {
        _boxBoundsValidator = boxBoundsValidator;
        _boxGeometryCalculator = boxGeometryCalculator;
    }

    public bool Validate(LevelGenerationContext context)
    {
        foreach (LandingPadSpawnData landingPad in context.LandingPads)
        {
            if (ValidateLandingPad(context.Template, landingPad) == false)
                return false;
        }

        return true;
    }

    private bool ValidateLandingPad(LevelTemplate template, LandingPadSpawnData landingPad)
    {
        if (_boxGeometryCalculator.TryCalculateLandingPadGeometry(template, landingPad, out BoxColliderGeometry geometry) == false)
            return false;

        return _boxBoundsValidator.Validate(template.MapBounds, geometry);
    }
}