using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class LevelGenerationPreparationTest
{
    private const int FirstLevelNumber = 1;
    private const int LastLevelNumber = 30;
    private const int MissingLevelNumber = 0;
    private const int AttemptsCount = 100;
    private const int FirstIndex = 0;
    private const int LastIndexOffset = 1;
    private const int MaxDeviation = 1;
    private const int MinObjectCount = 0;
    private const float MinProgressionFactor = 0f;
    private const float MaxProgressionFactor = 1f;

    private static readonly int[] ExpectedTemplates =
    {
        1, 1, 1, 1, 1,
        2, 3, 3, 2, 4,
        4, 4, 5, 4, 4,
        2, 5, 6, 6, 2,
        5, 3, 3, 4, 4,
        7, 6, 6, 6, 7
    };

    [MenuItem("Tools/Cosmoport/Test Level Generation Preparation")]
    public static void RunTest()
    {
        List<LevelGenerationConfig> configs = LoadConfigs();

        LevelObjectCountCalculator calculator = new LevelObjectCountCalculator();
        LevelGenerationParametersSelector selector = new LevelGenerationParametersSelector(calculator);
        LevelGenerationPreparer preparer = new LevelGenerationPreparer(configs, selector);

        HashSet<int> testedLevels = new HashSet<int>();

        foreach (LevelGenerationConfig config in configs)
        {
            ValidateConfig(config);

            for (int i = FirstIndex; i < config.LevelNumbers.Count; i++)
            {
                int levelNumber = config.LevelNumbers[i];

                Require(testedLevels.Add(levelNumber), $"Duplicate level: {levelNumber}");

                TestLevel(preparer, config, levelNumber, i);
            }
        }

        for (int levelNumber = FirstLevelNumber; levelNumber <= LastLevelNumber; levelNumber++)
        {
            Require(testedLevels.Contains(levelNumber), $"Missing level: {levelNumber}");
        }

        Require(preparer.Prepare(MissingLevelNumber) == null, "Missing level test failed");

        LevelGenerationPreparer emptyPreparer = new LevelGenerationPreparer(new List<LevelGenerationConfig>(), selector);

        Require(emptyPreparer.Prepare(FirstLevelNumber) == null, "Empty configs test failed");

        Debug.Log($"TEST PASSED. Tested levels: {testedLevels.Count}");
    }

    private static List<LevelGenerationConfig> LoadConfigs()
    {
        List<LevelGenerationConfig> configs = new List<LevelGenerationConfig>();
        string[] guids = AssetDatabase.FindAssets("t:LevelGenerationConfig");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            LevelGenerationConfig config = AssetDatabase.LoadAssetAtPath<LevelGenerationConfig>(path);

            if (config != null)
                configs.Add(config);
        }

        return configs;
    }

    private static void ValidateConfig(LevelGenerationConfig config)
    {
        Require(config.Template != null, $"{config.name}: Template is missing");
        Require(config.LevelNumbers != null && config.LevelNumbers.Count > FirstIndex, $"{config.name}: Level numbers are missing");
        Require(IsValidRange(config.ShipCountRange), $"{config.name}: Invalid ship count range");
        Require(IsValidRange(config.ObstacleCountRange), $"{config.name}: Invalid obstacle count range");
    }

    private static bool IsValidRange(Vector2Int range)
    {
        return range.x >= MinObjectCount && range.x <= range.y;
    }

    private static void TestLevel(LevelGenerationPreparer preparer, LevelGenerationConfig config, int levelNumber, int levelIndex)
    {
        Require(levelNumber >= FirstLevelNumber && levelNumber <= LastLevelNumber, $"Unexpected level: {levelNumber}");

        int expectedTemplateNumber = ExpectedTemplates[levelNumber - FirstLevelNumber];
        string expectedTemplateName = $"MapTemplate_{expectedTemplateNumber:00}";

        float progressionFactor = Mathf.InverseLerp(FirstIndex, config.LevelNumbers.Count - LastIndexOffset, levelIndex);

        SortedSet<int> shipCounts = new SortedSet<int>();
        SortedSet<int> obstacleCounts = new SortedSet<int>();

        for (int i = FirstIndex; i < AttemptsCount; i++)
        {
            LevelGenerationPreparationResult result = preparer.Prepare(levelNumber);

            Require(result != null, $"Level {levelNumber}: Result is null");
            Require(result.LevelNumber == levelNumber, "Incorrect level number");
            Require(result.Template == config.Template, "Incorrect template reference");
            Require(result.Template.name == expectedTemplateName, $"Level {levelNumber}: Incorrect template");
            Require(result.Parameters != null, "Parameters are missing");

            LevelGenerationParameters parameters = result.Parameters;

            Require(parameters.HasTimeLimit == config.HasTimeLimit, "Incorrect HasTimeLimit");
            Require(parameters.TimeLimit == config.TimeLimit, "Incorrect TimeLimit");

            ValidateObjectCount(parameters.ShipCount, config.ShipCountRange, progressionFactor);
            ValidateObjectCount(parameters.ObstacleCount, config.ObstacleCountRange, progressionFactor);

            shipCounts.Add(parameters.ShipCount);
            obstacleCounts.Add(parameters.ObstacleCount);
        }

        Debug.Log($"Level {levelNumber} | Template: {expectedTemplateName} | Ships: {string.Join(", ", shipCounts)} | Obstacles: {string.Join(", ", obstacleCounts)}");
    }

    private static void ValidateObjectCount(int count, Vector2Int range, float progressionFactor)
    {
        int baseCount = Mathf.RoundToInt(Mathf.Lerp(range.x, range.y, progressionFactor));

        Require(count >= range.x && count <= range.y, $"Count {count} is outside range {range}");

        if (progressionFactor == MinProgressionFactor || progressionFactor == MaxProgressionFactor)
        {
            Require(count == baseCount, "Incorrect boundary count");
            return;
        }

        Require(Mathf.Abs(count - baseCount) <= MaxDeviation, "Random deviation exceeded");
    }

    private static void Require(bool condition, string message)
    {
        if (condition == false)
            throw new InvalidOperationException(message);
    }
}
