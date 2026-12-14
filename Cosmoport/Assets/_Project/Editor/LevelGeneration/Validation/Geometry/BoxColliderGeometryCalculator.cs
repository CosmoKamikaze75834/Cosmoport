using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxColliderGeometryCalculator : MonoBehaviour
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