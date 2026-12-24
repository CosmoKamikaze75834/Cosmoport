using UnityEngine;

public class SpawnRotationGenerator
{
    private const float MinRotationAngle = 0f;
    private const float MaxRotationAngle = 360f;

    public Quaternion GenerateWorldRotation(Quaternion prefabRotation)
    {
        float angle = Random.Range(MinRotationAngle, MaxRotationAngle);

        return Quaternion.AngleAxis(angle, Vector3.up) * prefabRotation;
    }
}