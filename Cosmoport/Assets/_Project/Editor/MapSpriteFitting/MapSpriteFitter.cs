using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class MapSpriteFitter: EditorWindow
{
    private const float AxisTolerance = 0.0001f;

    public static void Fit(LevelTemplate reference, LevelTemplate target)
    {
        if (reference == null || reference.MapBounds == null || target == null || target.Map == null)
            throw new InvalidOperationException("Assign the reference MapBounds and target Map SpriteRenderer.");

        SpriteRenderer map = target.Map;
        Transform mapTransform = map.transform;

        if (mapTransform == target.transform || !mapTransform.IsChildOf(target.transform))
            throw new InvalidOperationException("The Map SpriteRenderer must be on a child of the target LevelTemplate.");

        BoxCollider[] colliders = reference.MapBounds.GetComponentsInChildren<BoxCollider>(true);
        BoxCollider referenceBox = null;

        foreach (BoxCollider collider in colliders)
        {
            if (!collider.enabled)
                continue;

            if (referenceBox != null)
                throw new InvalidOperationException("The reference MapBounds must contain exactly one enabled BoxCollider.");

            referenceBox = collider;
        }

        if (referenceBox == null)
            throw new InvalidOperationException("No enabled BoxCollider found on the reference MapBounds.");

        Bounds visible = MapSpriteVisibleBoundsReader.Read(map);
        Bounds required = CalculateRequiredBounds(referenceBox, reference.transform, target.transform, mapTransform);
        Vector3 scale = mapTransform.localScale;
        scale.x = required.size.x / visible.size.x;
        scale.y = required.size.y / visible.size.y;

        if (scale.x <= 0f || scale.y <= 0f || float.IsNaN(scale.x) || float.IsNaN(scale.y) || float.IsInfinity(scale.x) || float.IsInfinity(scale.y))
            throw new InvalidOperationException("Invalid sprite or reference dimensions.");

        Vector3 position = Quaternion.Inverse(mapTransform.localRotation) * mapTransform.localPosition;
        position.x = required.center.x - visible.center.x * scale.x;
        position.y = required.center.y - visible.center.y * scale.y;

        Undo.RecordObject(mapTransform, "Fit Map Sprite");
        mapTransform.localScale = scale;
        mapTransform.localPosition = mapTransform.localRotation * position;
        PrefabUtility.RecordPrefabInstancePropertyModifications(mapTransform);
        EditorUtility.SetDirty(mapTransform);
        EditorSceneManager.MarkSceneDirty(target.gameObject.scene);
        Debug.Log($"Fitted {target.name} Map. Scale: {scale}; Position: {mapTransform.localPosition}.", target);
    }

    private static Bounds CalculateRequiredBounds(BoxCollider box, Transform referenceRoot, Transform targetRoot, Transform map)
    {
        Vector3 center = ToMapAxes(box.center, box, referenceRoot, targetRoot, map);
        Vector3 x = ToMapAxes(box.center + Vector3.right, box, referenceRoot, targetRoot, map) - center;
        Vector3 y = ToMapAxes(box.center + Vector3.up, box, referenceRoot, targetRoot, map) - center;
        Vector3 z = ToMapAxes(box.center + Vector3.forward, box, referenceRoot, targetRoot, map) - center;

        bool aligned = (IsParallel(x, Vector3.right) && IsParallel(y, Vector3.up) || IsParallel(x, Vector3.up) && IsParallel(y, Vector3.right)) && IsParallel(z, Vector3.forward);

        if (!aligned)
            throw new InvalidOperationException("Map and reference BoxCollider must share the same plane and aligned axes (90-degree rotations are supported).");

        Vector3 half = box.size * 0.5f;
        Vector3 extents = Abs(x) * half.x + Abs(y) * half.y + Abs(z) * half.z;

        return new Bounds(center, extents * 2f);
    }

    private static Vector3 ToMapAxes(Vector3 point, BoxCollider box, Transform referenceRoot, Transform targetRoot, Transform map)
    {
        Vector3 rootPoint = referenceRoot.InverseTransformPoint(box.transform.TransformPoint(point));
        Vector3 parentPoint = map.parent.InverseTransformPoint(targetRoot.TransformPoint(rootPoint));

        return Quaternion.Inverse(map.localRotation) * parentPoint;
    }

    private static bool IsParallel(Vector3 axis, Vector3 direction)
    {
        return axis.sqrMagnitude > 0f && Vector3.Cross(axis.normalized, direction).sqrMagnitude <= AxisTolerance * AxisTolerance;
    }

    private static Vector3 Abs(Vector3 vector)
    {
        return new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
    }
}