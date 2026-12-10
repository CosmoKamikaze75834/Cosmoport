using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class MapSpawnPointVisualizerWindow : EditorWindow
{
    [SerializeField] private LevelTemplate _targetTemplate;
    [SerializeField] private LevelObjectCatalog _objectCatalog;

    [SerializeField] private bool _showShipSpawnPoints = true;
    [SerializeField] private bool _showLandingPadPoints = true;
    [SerializeField] private bool _showObstaclePoints = true;

    [MenuItem("Tools/Cosmoport/Visualize Spawn Points")]
    private static void OpenWindow()
    {
        GetWindow<MapSpawnPointVisualizerWindow>("Spawn Point Visualizer");
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
        SceneView.RepaintAll();
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
        SceneView.RepaintAll();
    }

    private void OnHierarchyChange()
    {
        SceneView.RepaintAll();
    }

    private void OnGUI()
    {
        EditorGUI.BeginChangeCheck();

        EditorGUILayout.LabelField("Configuration", EditorStyles.boldLabel);

        _targetTemplate = (LevelTemplate)EditorGUILayout.ObjectField("Target Template", _targetTemplate, typeof(LevelTemplate), true);
        _objectCatalog = (LevelObjectCatalog)EditorGUILayout.ObjectField("Object Catalog", _objectCatalog, typeof(LevelObjectCatalog), false);

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Visualization", EditorStyles.boldLabel);

        _showShipSpawnPoints = EditorGUILayout.Toggle("Ship Spawn Points", _showShipSpawnPoints);
        _showLandingPadPoints = EditorGUILayout.Toggle("Landing Pad Points", _showLandingPadPoints);
        _showObstaclePoints = EditorGUILayout.Toggle("Obstacle Points", _showObstaclePoints);

        if (EditorGUI.EndChangeCheck())
            SceneView.RepaintAll();
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (Event.current.type != EventType.Repaint)
            return;

        if (HasValidTarget() == false || _objectCatalog == null)
            return;

        DrawShipSpawnPoints();
        DrawLandingPadPoints();
        DrawObstaclePoints();
    }

    private bool HasValidTarget()
    {
        if (_targetTemplate == null)
            return false;

        PrefabStage prefabStage = PrefabStageUtility.GetCurrentPrefabStage();

        if (prefabStage == null)
            return false;

        return prefabStage.IsPartOfPrefabContents(_targetTemplate.gameObject);
    }

    private void DrawShipSpawnPoints()
    {
        if (_showShipSpawnPoints == false)
            return;

        if (SpawnObjectGeometryReader.TryGetShipRadius(_objectCatalog.Ships, out float radius))
            MapSpawnPointVisualizer.DrawShipSpawnPoints(_targetTemplate.ShipSpawnPoints, radius);
    }

    private void DrawLandingPadPoints()
    {
        if (_showLandingPadPoints == false)
            return;

        if (SpawnObjectGeometryReader.TryGetLandingPadBounds(_objectCatalog.LandingPads, out Bounds bounds))
            MapSpawnPointVisualizer.DrawLandingPadPoints(_targetTemplate.LandingPadPoints, bounds);
    }

    private void DrawObstaclePoints()
    {
        if (_showObstaclePoints == false)
            return;

        if (SpawnObjectGeometryReader.TryGetObstacleBounds(_objectCatalog.Obstacles, out Bounds bounds))
            MapSpawnPointVisualizer.DrawObstaclePoints(_targetTemplate.ObstaclePoints, bounds);
    }
}