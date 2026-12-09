using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class MapSpriteVisibleBoundsReader
{
    private const byte AlphaThreshold = 128;
    private const int InitialTextureSize = 2;

    public static Bounds Read(SpriteRenderer map)
    {
        Sprite sprite = map.sprite;

        if (sprite == null || map.drawMode != SpriteDrawMode.Simple || sprite.packed)
            throw new InvalidOperationException("Assign an unpacked sprite with Draw Mode Simple.");

        string path = AssetDatabase.GetAssetPath(sprite);
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;

        if (importer == null || importer.spriteImportMode != SpriteImportMode.Single || importer.alphaSource != TextureImporterAlphaSource.FromInput || !string.Equals(Path.GetExtension(path), ".png", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Use a Single PNG sprite with Alpha Source set to Input Texture Alpha.");

        Texture2D texture = new Texture2D(InitialTextureSize, InitialTextureSize, TextureFormat.RGBA32, false);

        try
        {
            if (!ImageConversion.LoadImage(texture, File.ReadAllBytes(path), false))
                throw new InvalidOperationException("Unable to read the PNG.");

            RectInt rectangle = FindOpaqueRectangle(texture);

            Vector2 min = ToSpritePoint(rectangle.min, texture, map);
            Vector2 max = ToSpritePoint(rectangle.max, texture, map);

            Vector2 center = (min + max) * 0.5f;
            Vector2 size = max - min;

            return new Bounds(new Vector3(center.x, center.y, 0f), new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), 0f));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(texture);
        }
    }

    private static RectInt FindOpaqueRectangle(Texture2D texture)
    {
        Color32[] pixels = texture.GetPixels32();

        int minX = texture.width;
        int minY = texture.height;
        int maxX = -1;
        int maxY = -1;

        for (int y = 0; y < texture.height; y++)
        {
            for (int x = 0; x < texture.width; x++)
            {
                if (pixels[y * texture.width + x].a < AlphaThreshold)
                    continue;

                minX = Mathf.Min(minX, x);
                minY = Mathf.Min(minY, y);

                maxX = Mathf.Max(maxX, x);
                maxY = Mathf.Max(maxY, y);
            }
        }

        if (maxX < minX || maxY < minY)
            throw new InvalidOperationException("The PNG has no opaque map area.");

        return new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    private static Vector2 ToSpritePoint(Vector2Int pixel, Texture2D texture, SpriteRenderer map)
    {
        Sprite sprite = map.sprite;

        float x = (pixel.x / (float)texture.width * sprite.rect.width - sprite.pivot.x) / sprite.pixelsPerUnit;
        float y = (pixel.y / (float)texture.height * sprite.rect.height - sprite.pivot.y) / sprite.pixelsPerUnit;

        return new Vector2(map.flipX ? -x : x, map.flipY ? -y : y);
    }
}