using UnityEngine;

public class LandingPadBoundsValidator : ILevelBoundsValidator
{
    private readonly BoxBoundsValidator _boxBoundsValidator;

    public LandingPadBoundsValidator(BoxBoundsValidator boxBoundsValidator)
    {
        _boxBoundsValidator = boxBoundsValidator;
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

    public bool ValidateLandingPad(LevelTemplate template, LandingPadSpawnData landingPad)
    {
        Transform prefabTransform = landingPad.Prefab.transform;

        if (landingPad.Prefab.LandingArea.TryGetComponent(out BoxCollider collider) == false)
            return false;

        Quaternion rotation = Quaternion.Inverse(template.transform.rotation) * prefabTransform.rotation;

        return _boxBoundsValidator.Validate(template, collider, prefabTransform, landingPad.Position, rotation);
    }
}