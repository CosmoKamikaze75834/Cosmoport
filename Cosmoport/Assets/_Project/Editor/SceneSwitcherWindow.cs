using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcherWindow : EditorWindow
{
    private string[] _scenePaths;
    private Vector2 _scrollPosition;

    [MenuItem("Tools/Scene Switcher")]
    public static void OpenWindow()
    {
        GetWindow<SceneSwitcherWindow>("Scene Switcher");
    }

    private void OnEnable()
    {
        RefreshScenes();

        EditorBuildSettings.sceneListChanged += RefreshScenes;
    }

    private void OnDisable()
    {
        EditorBuildSettings.sceneListChanged -= RefreshScenes;
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Project Scenes", EditorStyles.boldLabel);

        _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

        foreach (string scenePath in _scenePaths)
            DrawSceneButton(scenePath);

        EditorGUILayout.EndScrollView();

        if (GUILayout.Button("Refresh Scenes"))
            RefreshScenes();
    }

    private void RefreshScenes()
    {
        _scenePaths = EditorBuildSettings.scenes
            .Select(scene => scene.path)
            .ToArray();

        Repaint();
    }

    private void DrawSceneButton(string scenePath)
    {
        string sceneName = Path.GetFileNameWithoutExtension(scenePath);

        bool isActive = SceneManager.GetActiveScene().path == scenePath;

        string buttonName = isActive ? $"{sceneName} (Active)" : sceneName;

        using (new EditorGUI.DisabledScope(isActive || EditorApplication.isPlayingOrWillChangePlaymode))
        {
            if (GUILayout.Button(new GUIContent(buttonName, scenePath)))
                OpenScene(scenePath);
        }
    }

    private void OpenScene(string scenePath)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        Repaint();
    }
}
