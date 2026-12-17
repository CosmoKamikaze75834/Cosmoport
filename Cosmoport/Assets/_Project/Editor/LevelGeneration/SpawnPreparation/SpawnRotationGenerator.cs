using UnityEngine;

public class SpawnRotationGenerator
{
    private const float MinRotationAngle = 0f;
    private const float MaxRotationAngle = 360f;

    public Quaternion Generate(Quaternion templateRotation, Quaternion prefabRotation)
    {
        float angle = Random.Range(MinRotationAngle, MaxRotationAngle);

        Quaternion worldRotation = Quaternion.AngleAxis(angle, Vector3.up) * prefabRotation;

        return Quaternion.Inverse(templateRotation) * worldRotation;
    }
}