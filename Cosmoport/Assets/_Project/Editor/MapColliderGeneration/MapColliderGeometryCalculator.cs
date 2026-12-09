using System;
using System.Collections.Generic;
using UnityEngine;

public static  class MapColliderGeometryCalculator
{
    private const float AxisTolerance = 0.0001f;

    public static List<Bounds> Calculate(List<RectInt> rectangles, int width, int height, SpriteRenderer map, Transform target, float depth, float centerZ)
    {
        ValidateAxes(map.transform, target);
        List<Bounds> boxes = new List<Bounds>(rectangles.Count);

        foreach (RectInt rectangle in rectangles)
            boxes.Add(CalculateBox(rectangle, width, height, map, target, depth, centerZ));

        return boxes;
    }

    private static Bounds CalculateBox(RectInt rectangle, int width, int height, SpriteRenderer map, Transform target, float depth, float centerZ)
    {
        Vector3 first = PixelToLocal(rectangle.xMin, rectangle.yMin, width, height, map, target);
        Vector3 second = PixelToLocal(rectangle.xMax, rectangle.yMax, width, height, map, target);
        Vector3 center = (first + second) * 0.5f;
        Vector3 size = second - first;
        center.z = centerZ;
        size = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), depth);

        return new Bounds(center, size);
    }

    private static Vector3 PixelToLocal(int x, int y, int width, int height, SpriteRenderer map, Transform target)
    {
        Sprite sprite = map.sprite;
        float localX = (x / (float)width * sprite.rect.width - sprite.pivot.x) / sprite.pixelsPerUnit;
        float localY = (y / (float)height * sprite.rect.height - sprite.pivot.y) / sprite.pixelsPerUnit;

        if (map.flipX)
            localX = -localX;

        if (map.flipY)
            localY = -localY;

        return target.InverseTransformPoint(map.transform.TransformPoint(new Vector3(localX, localY, 0f)));
    }

    private static void ValidateAxes(Transform source, Transform target)
    {
        Vector3 origin = target.InverseTransformPoint(source.TransformPoint(Vector3.zero));
        Vector3 x = target.InverseTransformPoint(source.TransformPoint(Vector3.right)) - origin;
        Vector3 y = target.InverseTransformPoint(source.TransformPoint(Vector3.up)) - origin;

        bool aligned = x.sqrMagnitude > 0f && y.sqrMagnitude > 0f && (IsParallel(x, Vector3.right) && IsParallel(y, Vector3.up) || IsParallel(x, Vector3.up) && IsParallel(y, Vector3.right));

        if (!aligned)
            throw new InvalidOperationException("Map and MapBounds must share the same plane, with axes aligned or rotated by 90 degrees.");
    }

    private static bool IsParallel(Vector3 axis, Vector3 direction)
    {
        return Vector3.Cross(axis.normalized, direction).sqrMagnitude <= AxisTolerance * AxisTolerance;
    }
}
