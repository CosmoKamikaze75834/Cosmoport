using UnityEngine;

public class SpawnRotationGenerator
{
    private const float MinRotationAngle = 0f;
    private const float MaxRotationAngle = 360f;

    public Quaternion Generate(LevelTemplate template, Quaternion prefabRotation)
    {
        float angle = Random.Range(MinRotationAngle, MaxRotationAngle);
        Quaternion worldRotation = Quaternion.AngleAxis(angle, Vector3.up) * prefabRotation;

        return Quaternion.Inverse(template.transform.rotation) * worldRotation;
    }
}