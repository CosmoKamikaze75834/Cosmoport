using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class MapSpriteFitterWindow : EditorWindow
{
    [SerializeField] private LevelTemplate _reference;

    [MenuItem("Tools/Cosmoport/Fit Map Sprite")]
    private static void Open()
    {
        GetWindow<MapSpriteFitterWindow>("Fit Map Sprite");
    }

    private void OnGUI()
    {
        _reference = (LevelTemplate)EditorGUILayout.ObjectField("Reference Template", _reference, typeof(LevelTemplate), false);
        PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
        LevelTemplate target = stage != null ? stage.prefabContentsRoot.GetComponent<LevelTemplate>() : null;

        EditorGUILayout.LabelField("Target Template", target != null ? target.name : "Open a prefab in Prefab Mode");
        EditorGUILayout.HelpBox("Assign the rectangular reference prefab. Open the target prefab and assign its new sprite first. Only the target Map transform will change.", MessageType.Info);

        bool canFit = _reference != null && target != null && EditorUtility.IsPersistent(_reference) && AssetDatabase.GetAssetPath(_reference) != stage.assetPath && !EditorApplication.isPlayingOrWillChangePlaymode;

        using (new EditorGUI.DisabledScope(!canFit))
        {
            if (GUILayout.Button("Fit Sprite"))
                Fit(target);
        }
    }

    private void Fit(LevelTemplate target)
    {
        try
        {
            MapSpriteFitter.Fit(_reference, target);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Map sprite fitting failed: {exception.Message}", target);
        }
    }

    private void OnInspectorUpdate()
    {
        Repaint();
    }
}