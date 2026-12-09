using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MapColliderGenerator
{
    private const int ExactStep = 1;

    [MenuItem("CONTEXT/MapBounds/Generate Box Colliders")]
    private static void Generate(MenuCommand command)
    {
        MapBounds mapBounds = (MapBounds)command.context;

        try
        {
            Generate(mapBounds);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Map collider generation failed: {exception.Message}", mapBounds);
        }
    }

    private static void Generate(MapBounds mapBounds)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Exit Play Mode first.");

        PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();

        if (stage == null || mapBounds.gameObject.scene != stage.scene)
            throw new InvalidOperationException("Open the target prefab in Prefab Mode first.");

        LevelTemplate template = mapBounds.GetComponentInParent<LevelTemplate>();

        if (template == null || template.Map == null || template.Map.sprite == null)
            throw new InvalidOperationException("Assign the Map SpriteRenderer and its sprite in LevelTemplate.");

        if (template.MapBounds != mapBounds)
            throw new InvalidOperationException("Select the MapBounds assigned in LevelTemplate.");

        BoxCollider[] existing = MapColliderApplier.GetExisting(mapBounds, out float depth, out float centerZ);
        List<Bounds> boxes = MapSpriteGeometryReader.Read(template.Map, mapBounds.transform, depth, centerZ, out int step);

        if (step != ExactStep && !EditorUtility.DisplayDialog("Approximate map geometry", $"The PNG has irregular edges. Generate {boxes.Count} colliders using an {step}-pixel sampling grid? Check the result visually.", "Generate", "Cancel"))
            return;

        MapColliderApplier.Apply(mapBounds, existing, boxes);
    }
}