using UnityEngine;

public class BoxBoundsValidator
{
    private const float HalfSizeMultiplier = 0.5f;
    private const int MinSampleCoordinate = -1;
    private const int MaxSampleCoordinate = 1;

    public bool Validate(LevelTemplate template, BoxCollider collider, Transform prefabTransform, Vector3 position, Quaternion rotation)
    {
        Vector3 worldPosition = template.transform.TransformPoint(position);

        Quaternion worldRotation = template.transform.rotation * rotation;
        Quaternion rotationOffset = worldRotation * Quaternion.Inverse(prefabTransform.rotation);

        Vector3 halfSize = collider.size * HalfSizeMultiplier;

        for (int x = MinSampleCoordinate; x <= MaxSampleCoordinate; x++)
        {
            for (int y = MinSampleCoordinate; y <= MaxSampleCoordinate; y++)
            {
                for (int z = MinSampleCoordinate; z <= MaxSampleCoordinate; z++)
                {
                    Vector3 localPoint = collider.center + Vector3.Scale(halfSize, new Vector3(x, y, z));
                    Vector3 prefabPoint = collider.transform.TransformPoint(localPoint);
                    Vector3 pointOffset = prefabPoint - prefabTransform.position;
                    Vector3 worldPoint = worldPosition + rotationOffset * pointOffset;

                    if (template.MapBounds.Contains(worldPoint) == false)
                        return false;
                }
            }
        }

        return true;
    }
}