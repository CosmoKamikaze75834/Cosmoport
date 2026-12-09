using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class MapSpriteGeometryReader
{
    private const int ExactStep = 1;
    private const int ApproximateStep = 8;
    private const int MaxColliders = 64;
    private const int InitialTextureSize = 2;

    public static List<Bounds> Read(SpriteRenderer map, Transform target, float depth, float centerZ, out int step)
    {
        Sprite sprite = map.sprite;

        if (map.drawMode != SpriteDrawMode.Simple || sprite.packed)
            throw new InvalidOperationException("Use an unpacked Single sprite with Draw Mode Simple.");

        string assetPath = AssetDatabase.GetAssetPath(sprite);
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;

        if (importer == null || importer.spriteImportMode != SpriteImportMode.Single || !string.Equals(Path.GetExtension(assetPath), ".png", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Use a PNG imported as Sprite (2D and UI), Sprite Mode Single.");

        if (importer.alphaSource != TextureImporterAlphaSource.FromInput)
            throw new InvalidOperationException("Set the PNG Alpha Source to Input Texture Alpha.");

        Texture2D source = new Texture2D(InitialTextureSize, InitialTextureSize, TextureFormat.RGBA32, false);
        step = ExactStep;

        try
        {
            if (!ImageConversion.LoadImage(source, File.ReadAllBytes(assetPath), false))
                throw new InvalidOperationException("Could not read the PNG file.");

            Color32[] pixels = source.GetPixels32();
            List<RectInt> rectangles = MapRectangleBuilder.Build(pixels, source.width, source.height, step);

            if (rectangles.Count > MaxColliders)
            {
                step = ApproximateStep;
                rectangles = MapRectangleBuilder.Build(pixels, source.width, source.height, step);
            }

            if (rectangles.Count == 0)
                throw new InvalidOperationException("No opaque map area found.");

            if (rectangles.Count > MaxColliders)
                throw new InvalidOperationException("Too many rectangles. Use a clean, rectilinear PNG with a transparent background.");

            return MapColliderGeometryCalculator.Calculate(rectangles, source.width, source.height, map, target, depth, centerZ);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(source);
        }
    }
}
