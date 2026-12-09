using System.Collections.Generic;
using UnityEngine;

public static class MapRectangleBuilder
{
    private const byte AlphaThreshold = 128;

    public static List<RectInt> Build(Color32[] pixels, int width, int height, int step)
    {
        List<RectInt> result = new List<RectInt>();
        Dictionary<Vector2Int, RectInt> active = new Dictionary<Vector2Int, RectInt>();

        for (int y = 0; y < height; y += step)
        {
            int top = Mathf.Min(y + step, height);
            int sampleY = y + (top - y) / 2;
            Dictionary<Vector2Int, RectInt> next = new Dictionary<Vector2Int, RectInt>();
            int runStart = -1;

            for (int x = 0; x < width; x += step)
            {
                int right = Mathf.Min(x + step, width);
                int sampleX = x + (right - x) / 2;
                bool solid = pixels[sampleY * width + sampleX].a >= AlphaThreshold;

                if (solid && runStart < 0)
                    runStart = x;

                if (!solid && runStart >= 0)
                {
                    AddRun(runStart, x, y, top, active, next);
                    runStart = -1;
                }
            }

            if (runStart >= 0)
                AddRun(runStart, width, y, top, active, next);

            foreach (KeyValuePair<Vector2Int, RectInt> item in active)
            {
                if (!next.ContainsKey(item.Key))
                    result.Add(item.Value);
            }

            active = next;
        }

        result.AddRange(active.Values);
        result.Sort((first, second) => first.y != second.y ? first.y.CompareTo(second.y) : first.x.CompareTo(second.x));

        return result;
    }

    private static void AddRun(int start, int end, int y, int top, Dictionary<Vector2Int, RectInt> active, Dictionary<Vector2Int, RectInt> next)
    {
        Vector2Int key = new Vector2Int(start, end);
        int bottom = active.TryGetValue(key, out RectInt previous) ? previous.y : y;
        next.Add(key, new RectInt(start, bottom, end - start, top - bottom));
    }
}