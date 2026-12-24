using UnityEngine;

public class SpawnTransformCalculator
{
    private readonly SpawnRotationGenerator _rotationGenerator;

    public SpawnTransformCalculator(SpawnRotationGenerator rotationGenerator)
    {
        _rotationGenerator = rotationGenerator;
    }

    public Vector3 CalculateLocalPosition(Transform template, Vector3 worldPosition)
    {
        return template.InverseTransformPoint(worldPosition);
    }

    public Quaternion CalculateLocalRotation(Transform template, Quaternion worldRotation)
    {
        return Quaternion.Inverse(template.rotation) * worldRotation;
    }

    public Quaternion CalculateRandomLocalRotation(Transform template, Quaternion prefabRotation)
    {
        Quaternion worldRotation = _rotationGenerator.GenerateWorldRotation(prefabRotation);
        return CalculateLocalRotation(template, worldRotation);
    }
}