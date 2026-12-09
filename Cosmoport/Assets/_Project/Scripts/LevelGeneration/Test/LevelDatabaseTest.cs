using System.Collections.Generic;
using UnityEngine;

public class LevelDatabaseTest : MonoBehaviour
{
    private const int TestLevelNumber = 1;
    private const int MissingLevelNumber = 99;
    private const int ExpectedLevelCount = 1;

    [SerializeField] private LevelGenerationConfig _config;
    [SerializeField] private LevelObjectCatalog _catalog;

    [ContextMenu("Test Level Database")]
    private void TestDatabase()
    {
        LevelDatabase database = ScriptableObject.CreateInstance<LevelDatabase>();
        LevelData levelData = ScriptableObject.CreateInstance<LevelData>();

        List<ShipSpawnData> ships = new List<ShipSpawnData>
        {
            new ShipSpawnData(_catalog.Ships[0], Vector3.zero, Quaternion.identity)
        };

        List<LandingPadSpawnData> landingPads = new List<LandingPadSpawnData>
        {
            new LandingPadSpawnData(_catalog.LandingPads[0], Vector3.right)
        };

        List<ObstacleSpawnData> obstacles = new List<ObstacleSpawnData>
        {
            new ObstacleSpawnData(_catalog.Obstacles[0], Vector3.forward, Quaternion.identity)
        };

        levelData.Initialize(TestLevelNumber, _config.AvailableTemplates[0], ships, landingPads, obstacles, _config.HasTimeLimit, _config.TimeLimit);

        Check("Level initialization", levelData.LevelNumber == TestLevelNumber);
        Check("Template", levelData.Template == _config.AvailableTemplates[0]);
        Check("Ships", levelData.Ships.Count == ships.Count);
        Check("Landing pads", levelData.LandingPads.Count == landingPads.Count);
        Check("Obstacles", levelData.Obstacles.Count == obstacles.Count);
        Check("Time limit", levelData.TimeLimit == _config.TimeLimit);
        Check("Has time limit", levelData.HasTimeLimit == _config.HasTimeLimit);

        Check("Add level", database.AddLevel(levelData));
        Check("Level count", database.LevelCount == ExpectedLevelCount);

        bool isFound = database.TryGetLevel(TestLevelNumber, out LevelData foundLevel);

        Check("Get existing level", isFound && foundLevel == levelData);
        Check("Get missing level", !database.TryGetLevel(MissingLevelNumber, out _));
        Check("Reject duplicate", !database.AddLevel(levelData));
        Check("Reject null", !database.AddLevel(null));
        Check("Final level count", database.LevelCount == ExpectedLevelCount);

        DestroyImmediate(levelData);
        DestroyImmediate(database);
    }

    private void Check(string testName, bool result)
    {
        if (result)
            Debug.Log($"PASS: {testName}");
        else
            Debug.LogError($"FAIL: {testName}");
    }
}