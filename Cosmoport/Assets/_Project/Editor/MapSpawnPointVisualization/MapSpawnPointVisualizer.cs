using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class MapSpawnPointVisualizer
{
    private static readonly Color _shipColor = Color.cyan;
    private static readonly Color _landingPadColor = Color.green;
    private static readonly Color _obstacleColor = new Color(1f, 0.5f, 0f);

    public static void DrawShipSpawnPoints(IReadOnlyList<Transform> points, float radius)
    {
        using (new Handles.DrawingScope(_shipColor, Matrix4x4.identity))
        {
            foreach (Transform point in points)
                Handles.DrawWireDisc(point.position, Vector3.up, radius);
        }
    }

    public static void DrawLandingPadPoints(IReadOnlyList<Transform> points, Bounds bounds)
    {
        DrawRectangles(points, bounds, _landingPadColor);
    }

    public static void DrawObstaclePoints(IReadOnlyList<Transform> points, Bounds bounds)
    {
        DrawRectangles(points, bounds, _obstacleColor);
    }

    private static void DrawRectangles(IReadOnlyList<Transform> points, Bounds bounds, Color color)
    {
        using (new Handles.DrawingScope(color, Matrix4x4.identity))
        {
            foreach (Transform point in points)
            {
                Vector3 position = point.position;

                Vector3 min = position + bounds.min;
                Vector3 max = position + bounds.max;

                Vector3 bottomLeft = new Vector3(min.x, position.y, min.z);
                Vector3 topLeft = new Vector3(min.x, position.y, max.z);
                Vector3 topRight = new Vector3(max.x, position.y, max.z);
                Vector3 bottomRight = new Vector3(max.x, position.y, min.z);

                Handles.DrawPolyLine(bottomLeft, topLeft, topRight, bottomRight, bottomLeft);
            }
        }
    }
}