using System.Collections.Generic;
using UnityEngine;

public class BoxColliderGeometryCalculator
{
    private const float HalfSizeMultiplier = 0.5f;

    public BoxColliderGeometry Calculate(LevelTemplate template, BoxCollider collider, Transform prefabTransform, Vector3 position, Quaternion rotation)
    {
        Vector3 worldPosition = template.transform.TransformPoint(position);
        Quaternion worldRotation = template.transform.rotation * rotation;
        Quaternion rotationOffset = worldRotation * Quaternion.Inverse(prefabTransform.rotation);

        Vector3 center = CalculateCenter(collider, prefabTransform, worldPosition, rotationOffset);
        Quaternion colliderRotation = rotationOffset * collider.transform.rotation;
        Vector3 scaledHalfSize = CalculateScaledHalfSize(collider);

        return new BoxColliderGeometry(center, colliderRotation, scaledHalfSize);
    }

    public bool TryCalculateLandingPadGeometries(LevelGenerationContext context, out List<BoxColliderGeometry> geometries)
    {
        geometries = new List<BoxColliderGeometry>();

        foreach (LandingPadSpawnData landingPad in context.LandingPads)
        {
            if (TryCalculateLandingPadGeometry(context.Template, landingPad, out BoxColliderGeometry geometry) == false)
                return false;

            geometries.Add(geometry);
        }

        return true;
    }

    public List<BoxColliderGeometry> CalculateObstacleGeometries(LevelGenerationContext context)
    {
        List<BoxColliderGeometry> geometries = new List<BoxColliderGeometry>();

        foreach (ObstacleSpawnData obstacle in context.Obstacles)
        {
            BoxColliderGeometry geometry = Calculate(context.Template, obstacle.Prefab.Collider, obstacle.Prefab.transform, obstacle.Position, obstacle.Rotation);

            geometries.Add(geometry);
        }

        return geometries;
    }

    private bool TryCalculateLandingPadGeometry(LevelTemplate template, LandingPadSpawnData landingPad, out BoxColliderGeometry geometry)
    {
        geometry = null;

        if (landingPad.Prefab.LandingArea.TryGetComponent(out BoxCollider collider) == false)
            return false;

        Transform prefabTransform = landingPad.Prefab.transform;
        Quaternion rotation = Quaternion.Inverse(template.transform.rotation) * prefabTransform.rotation;

        geometry = Calculate(template, collider, prefabTransform, landingPad.Position, rotation);

        return true;
    }

    private Vector3 CalculateCenter(BoxCollider collider, Transform prefabTransform, Vector3 worldPosition, Quaternion rotationOffset)
    {
        Vector3 colliderCenter = collider.transform.TransformPoint(collider.center);
        Vector3 centerOffset = colliderCenter - prefabTransform.position;

        return worldPosition + rotationOffset * centerOffset;
    }

    private Vector3 CalculateScaledHalfSize(BoxCollider collider)
    {
        Vector3 halfSize = collider.size * HalfSizeMultiplier;
        Vector3 colliderScale = collider.transform.lossyScale;
        Vector3 absoluteScale = new Vector3(Mathf.Abs(colliderScale.x), Mathf.Abs(colliderScale.y), Mathf.Abs(colliderScale.z));

        return Vector3.Scale(halfSize, absoluteScale);
    }
}