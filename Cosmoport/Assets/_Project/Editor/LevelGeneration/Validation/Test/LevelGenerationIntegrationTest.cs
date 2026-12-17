using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LevelGenerationIntegrationTest
{
    private const int FirstLevel = 1;
    private const int LastLevel = 30;
    private const int AttemptsPerLevel = 100;
    private const int RandomSeed = 1729;
    private const float PositionTolerance = 0.001f;

    private readonly LevelObjectCatalog _catalog;
    private readonly IReadOnlyList<LevelGenerationConfig> _configs;
    private readonly LevelGenerationPreparer _preparer;
    private readonly LandingPadGenerator _landingPadGenerator;
    private readonly ShipGenerator _shipGenerator;
    private readonly ObstacleGenerator _obstacleGenerator;
    private readonly List<ILevelGenerationConstraint> _constraints;
    private readonly LevelGenerationValidator _validator;
    private readonly ShipPadBalanceConstraint _balanceConstraint;

    private readonly Statistics _total = new Statistics();

    public LevelGenerationIntegrationTest(LevelObjectCatalog catalog, ObjectDistanceConfig distanceConfig, IReadOnlyList<LevelGenerationConfig> configs)
    {
        _catalog = catalog;
        _configs = configs;

        LevelObjectCountCalculator countCalculator = new LevelObjectCountCalculator();
        LevelGenerationParametersSelector parametersSelector = new LevelGenerationParametersSelector(countCalculator);

        _preparer = new LevelGenerationPreparer(configs, parametersSelector);

        RandomElementSelector elementSelector = new RandomElementSelector();
        PlacementPointSelector pointSelector = new PlacementPointSelector(elementSelector);
        SpawnRotationGenerator rotationGenerator = new SpawnRotationGenerator();

        _landingPadGenerator = new LandingPadGenerator(catalog, pointSelector, elementSelector);
        _shipGenerator = new ShipGenerator(catalog, pointSelector, elementSelector, rotationGenerator);
        _obstacleGenerator = new ObstacleGenerator(catalog, pointSelector, elementSelector, rotationGenerator);

        _balanceConstraint = new ShipPadBalanceConstraint();
        _constraints = CreateConstraints(distanceConfig);
        _validator = new LevelGenerationValidator(_constraints);
    }

    private List<ILevelGenerationConstraint> CreateConstraints(ObjectDistanceConfig distanceConfig)
    {
        ObjectPairChecker pairChecker = new ObjectPairChecker();
        ShipCollisionCenterCalculator centerCalculator = new ShipCollisionCenterCalculator();
        BoxColliderGeometryCalculator geometryCalculator = new BoxColliderGeometryCalculator();
        BoxBoundsValidator boxBoundsValidator = new BoxBoundsValidator();
        BoxOverlapChecker boxOverlapChecker = new BoxOverlapChecker();
        CircleBoxDistanceCalculator circleBoxCalculator = new CircleBoxDistanceCalculator();

        ShipObstacleDistanceCalculator shipDistanceCalculator = new ShipObstacleDistanceCalculator(centerCalculator, geometryCalculator, circleBoxCalculator);

        BoxDistanceCalculator boxDistanceCalculator = new BoxDistanceCalculator(boxOverlapChecker, circleBoxCalculator);

        List<ILevelBoundsValidator> boundsValidators = new List<ILevelBoundsValidator>
        {
            new ShipBoundsValidator(centerCalculator),
            new LandingPadBoundsValidator(boxBoundsValidator),
            new ObstacleBoundsValidator(boxBoundsValidator)
        };

        List<IObjectOverlapValidator> overlapValidators = new List<IObjectOverlapValidator>
        {
            new ShipOverlapValidator(centerCalculator, pairChecker),
            new ShipObstacleOverlapValidator(shipDistanceCalculator, pairChecker, circleBoxCalculator),
            new ObstacleOverlapValidator(geometryCalculator, boxOverlapChecker, pairChecker),
            new LandingPadObstacleOverlapValidator(geometryCalculator, boxOverlapChecker, pairChecker)
        };

        List<IObjectDistanceValidator> distanceValidators = new List<IObjectDistanceValidator>
        {
            new ShipObstacleDistanceValidator(pairChecker, distanceConfig, shipDistanceCalculator),
            new LandingPadObstacleDistanceValidator(geometryCalculator, pairChecker, boxDistanceCalculator, distanceConfig)
        };

        return new List<ILevelGenerationConstraint>
        {
            new LevelBoundsConstraint(boundsValidators),
            new ObjectOverlapConstraint(overlapValidators),
            new ObjectDistanceConstraint(distanceValidators),
            new ShipSpawnConstraint(pairChecker, centerCalculator, geometryCalculator, circleBoxCalculator),
            _balanceConstraint
        };
    }

    [MenuItem("Tools/Cosmoport/Test Level Generation Integration")]
    private static void Run()
    {
        LevelObjectCatalog catalog = null;
        ObjectDistanceConfig distanceConfig = null;

        foreach (UnityEngine.Object selectedObject in Selection.objects)
        {
            if (selectedObject is LevelObjectCatalog selectedCatalog)
                catalog = selectedCatalog;

            if (selectedObject is ObjectDistanceConfig selectedConfig)
                distanceConfig = selectedConfig;
        }

        if (catalog == null)
        {
            Debug.LogError("Select LevelObjectCatalog in the Project window.");
            return;
        }

        if (distanceConfig == null)
        {
            string[] distanceGuids = AssetDatabase.FindAssets("t:ObjectDistanceConfig");

            if (distanceGuids.Length != 1)
            {
                Debug.LogError("Select LevelObjectCatalog and ObjectDistanceConfig together.");
                return;
            }

            string path = AssetDatabase.GUIDToAssetPath(distanceGuids[0]);

            distanceConfig = AssetDatabase.LoadAssetAtPath<ObjectDistanceConfig>(path);
        }

        if (distanceConfig == null)
        {
            Debug.LogError("ObjectDistanceConfig not found.");
            return;
        }

        if (catalog.Ships.Count == 0 || catalog.LandingPads.Count == 0 || catalog.Obstacles.Count == 0)
        {
            Debug.LogError("LevelObjectCatalog contains empty prefab collections.");
            return;
        }

        float shipDistance = distanceConfig.MinShipObstacleDistance;
        float padDistance = distanceConfig.MinLandingPadObstacleDistance;

        if (shipDistance < 0f || float.IsNaN(shipDistance) || float.IsInfinity(shipDistance) || padDistance < 0f || float.IsNaN(padDistance) || float.IsInfinity(padDistance))
        {
            Debug.LogError("ObjectDistanceConfig contains invalid distances.");
            return;
        }

        List<LevelGenerationConfig> configs = new List<LevelGenerationConfig>();

        string[] configGuids = AssetDatabase.FindAssets("t:LevelGenerationConfig");

        foreach (string guid in configGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            LevelGenerationConfig config = AssetDatabase.LoadAssetAtPath<LevelGenerationConfig>(path);

            if (config != null)
                configs.Add(config);
        }

        LevelGenerationIntegrationTest test = new LevelGenerationIntegrationTest(catalog, distanceConfig, configs);

        test.RunTests();
    }

    private void RunTests()
    {
        if (ValidateConfigurationCoverage() == false)
            return;

        UnityEngine.Random.State previousState = UnityEngine.Random.state;

        try
        {
            UnityEngine.Random.InitState(RandomSeed);

            for (int levelNumber = FirstLevel; levelNumber <= LastLevel; levelNumber++)
                TestLevel(levelNumber);
        }
        finally
        {
            UnityEngine.Random.state = previousState;
        }

        Debug.Log($"Level generation integration testing completed. Seed: {RandomSeed}. {_total.GetSummary()}");

        Debug.Log($"Rejection reasons (non-exclusive): {_total.GetReasons()}");
    }

    private bool ValidateConfigurationCoverage()
    {
        bool valid = true;

        for (int levelNumber = FirstLevel; levelNumber <= LastLevel; levelNumber++)
        {
            int count = 0;

            foreach (LevelGenerationConfig config in _configs)
            {
                foreach (int configuredLevel in config.LevelNumbers)
                {
                    if (configuredLevel != levelNumber)
                        continue;

                    count++;

                    if (config.Template != null)
                        continue;

                    valid = false;

                    Debug.LogError($"Level {levelNumber} has a missing template in {config.name}.");
                }
            }

            if (count == 1)
                continue;

            valid = false;

            Debug.LogError($"Level {levelNumber}: expected one configuration entry, found {count}.");
        }

        return valid;
    }

    private void TestLevel(int levelNumber)
    {
        Statistics statistics = new Statistics();

        for (int attempt = 1; attempt <= AttemptsPerLevel; attempt++)
        {
            statistics.Attempts++;

            string description = $"Level {levelNumber} | Attempt {attempt}";

            try
            {
                TestAttempt(levelNumber, statistics);
            }
            catch (Exception exception)
            {
                statistics.Errors++;

                Debug.LogError($"{description} | {exception}");
            }
        }

        _total.Add(statistics);

        Debug.Log($"Level {levelNumber} | {statistics.GetSummary()} | {statistics.GetReasons()}");

        if (statistics.Accepted == 0)
            Debug.LogWarning($"Level {levelNumber}: no accepted generation in {AttemptsPerLevel} attempts.");
    }

    private void TestAttempt(int levelNumber, Statistics statistics)
    {
        LevelGenerationPreparationResult preparation = _preparer.Prepare(levelNumber);

        if (preparation == null || preparation.Template == null)
            throw new InvalidOperationException("Level preparation failed.");

        LevelTemplate template = preparation.Template;

        LevelGenerationParameters parameters = preparation.Parameters;

        CheckPreparation(levelNumber, preparation);

        List<LandingPadSpawnData> landingPads = _landingPadGenerator.Generate(preparation);

        CheckGeneratedObjects(landingPads, parameters.ShipCount, _catalog.LandingPads, template, template.LandingPadPoints, pad => pad.Prefab, pad => pad.Position, "Landing pads");

        List<ShipSpawnData> ships = _shipGenerator.Generate(template, landingPads);

        // The current greedy ship generator can run out of suitable points.
        if (ships == null)
        {
            statistics.ShipGenerationFailed++;
            return;
        }

        CheckGeneratedObjects(ships, parameters.ShipCount, _catalog.Ships, template, template.ShipSpawnPoints, ship => ship.Prefab, ship => ship.Position, "Ships");

        List<ObstacleSpawnData> obstacles = _obstacleGenerator.Generate(template, parameters.ObstacleCount);

        CheckGeneratedObjects(obstacles, parameters.ObstacleCount, _catalog.Obstacles, template, template.ObstaclePoints, obstacle => obstacle.Prefab, obstacle => obstacle.Position, "Obstacles");

        if (HasMatchingColorCounts(ships, landingPads) == false)
            throw new InvalidOperationException("Generator produced an invalid ship-pad color balance.");

        LevelGenerationContext context = new LevelGenerationContext(template, ships, landingPads, obstacles);

        List<string> rejectionReasons = GetRejectionReasons(context);

        bool expectedResult = rejectionReasons.Count == 0;

        bool actualResult = _validator.Validate(context);

        if (actualResult != expectedResult)
            throw new InvalidOperationException($"Aggregate validator mismatch. Expected: {expectedResult}. Actual: {actualResult}. Reasons: {string.Join(", ", rejectionReasons)}");

        if (actualResult == false)
        {
            foreach (string reason in rejectionReasons)
                statistics.AddReason(reason);

            statistics.Rejected++;

            return;
        }

        // Negative control: removing one ship must invalidate an accepted context.
        if (ships.Count > 0)
        {
            TestBrokenBalance(context);

            statistics.NegativeControlsPassed++;
        }

        statistics.Accepted++;
    }

    private void CheckPreparation(int levelNumber, LevelGenerationPreparationResult preparation)
    {
        if (preparation.LevelNumber != levelNumber)
            throw new InvalidOperationException("Incorrect level number in preparation result.");

        LevelGenerationConfig expectedConfig = FindConfig(levelNumber);

        LevelGenerationParameters parameters = preparation.Parameters;

        if (preparation.Template != expectedConfig.Template)
            throw new InvalidOperationException("Incorrect template in preparation result.");

        if (parameters.ShipCount < expectedConfig.ShipCountRange.x || parameters.ShipCount > expectedConfig.ShipCountRange.y)
            throw new InvalidOperationException("Ship count is outside its configured range.");

        if (parameters.ObstacleCount < expectedConfig.ObstacleCountRange.x || parameters.ObstacleCount > expectedConfig.ObstacleCountRange.y)
            throw new InvalidOperationException("Obstacle count is outside its configured range.");

        if (parameters.HasTimeLimit != expectedConfig.HasTimeLimit)
            throw new InvalidOperationException("Incorrect time limit flag.");

        if (parameters.HasTimeLimit && Mathf.Approximately(parameters.TimeLimit, expectedConfig.TimeLimit) == false)
            throw new InvalidOperationException("Incorrect time limit value.");
    }

    private LevelGenerationConfig FindConfig(int levelNumber)
    {
        foreach (LevelGenerationConfig config in _configs)
        {
            foreach (int configuredLevel in config.LevelNumbers)
            {
                if (configuredLevel == levelNumber)
                    return config;
            }
        }

        throw new InvalidOperationException($"Configuration not found for level {levelNumber}.");
    }

    private void CheckGeneratedObjects<TData, TPrefab>(IReadOnlyList<TData> objects, int expectedCount, IReadOnlyList<TPrefab> prefabs, LevelTemplate template, IReadOnlyList<Transform> availablePoints, Func<TData, TPrefab> prefabSelector, Func<TData, Vector3> positionSelector, string description) where TPrefab : Component
    {
        if (objects == null)
            throw new InvalidOperationException($"{description}: generator returned null.");

        if (objects.Count != expectedCount)
            throw new InvalidOperationException($"{description}: expected {expectedCount}, got {objects.Count}.");

        List<Vector3> usedPositions = new List<Vector3>();

        foreach (TData item in objects)
        {
            TPrefab prefab = prefabSelector(item);

            Vector3 position = positionSelector(item);

            if (prefab == null || ContainsPrefab(prefabs, prefab) == false)
                throw new InvalidOperationException($"{description}: prefab is missing or not in the catalog.");

            if (IsAvailablePosition(template, availablePoints, position) == false)
                throw new InvalidOperationException($"{description}: position is not a configured spawn point: {position}.");

            foreach (Vector3 usedPosition in usedPositions)
            {
                if (ArePositionsEqual(usedPosition, position))
                    throw new InvalidOperationException($"{description}: duplicate spawn position: {position}.");
            }

            usedPositions.Add(position);
        }
    }

    private bool ContainsPrefab<T>(IReadOnlyList<T> prefabs, T prefab) where T : Component
    {
        foreach (T candidate in prefabs)
        {
            if (candidate == prefab)
                return true;
        }

        return false;
    }

    private bool IsAvailablePosition(LevelTemplate template, IReadOnlyList<Transform> points, Vector3 position)
    {
        foreach (Transform point in points)
        {
            Vector3 localPosition = template.transform.InverseTransformPoint(point.position);

            if (ArePositionsEqual(position, localPosition))
                return true;
        }

        return false;
    }

    private bool ArePositionsEqual(Vector3 first, Vector3 second)
    {
        return (first - second).sqrMagnitude <= PositionTolerance * PositionTolerance;
    }

    private bool HasMatchingColorCounts(IReadOnlyList<ShipSpawnData> ships, IReadOnlyList<LandingPadSpawnData> landingPads)
    {
        if (ships.Count != landingPads.Count)
            return false;

        // Independent count check: remove one matching pad for each ship.
        List<LandingPadSpawnData> remainingPads = new List<LandingPadSpawnData>(landingPads);

        foreach (ShipSpawnData ship in ships)
        {
            int matchingIndex = -1;

            for (int i = 0; i < remainingPads.Count; i++)
            {
                if (remainingPads[i].Prefab.ShipType != ship.Prefab.ShipType)
                    continue;

                matchingIndex = i;

                break;
            }

            if (matchingIndex < 0)
                return false;

            remainingPads.RemoveAt(matchingIndex);
        }

        return remainingPads.Count == 0;
    }

    private List<string> GetRejectionReasons(LevelGenerationContext context)
    {
        List<string> reasons = new List<string>();

        foreach (ILevelGenerationConstraint constraint in _constraints)
        {
            if (constraint.Validate(context) == false)
                reasons.Add(constraint.GetType().Name);
        }

        return reasons;
    }

    private void TestBrokenBalance(LevelGenerationContext context)
    {
        List<ShipSpawnData> ships = new List<ShipSpawnData>(context.Ships);

        ships.RemoveAt(ships.Count - 1);

        LevelGenerationContext invalidContext = new LevelGenerationContext(context.Template, ships, context.LandingPads, context.Obstacles);

        if (_balanceConstraint.Validate(invalidContext) || _validator.Validate(invalidContext))
            throw new InvalidOperationException("Negative control failed: missing ship was accepted.");
    }

    private class Statistics
    {
        private const float PercentMultiplier = 100f;

        private readonly Dictionary<string, int> _reasons = new Dictionary<string, int>();

        public int Attempts;
        public int Accepted;
        public int Rejected;
        public int ShipGenerationFailed;
        public int Errors;
        public int NegativeControlsPassed;

        public void AddReason(string reason, int count = 1)
        {
            if (_reasons.ContainsKey(reason))
                _reasons[reason] += count;
            else
                _reasons.Add(reason, count);
        }

        public void Add(Statistics other)
        {
            Attempts += other.Attempts;
            Accepted += other.Accepted;
            Rejected += other.Rejected;
            ShipGenerationFailed += other.ShipGenerationFailed;
            Errors += other.Errors;
            NegativeControlsPassed += other.NegativeControlsPassed;

            foreach (KeyValuePair<string, int> reason in other._reasons)
                AddReason(reason.Key, reason.Value);
        }

        public string GetSummary()
        {
            float acceptanceRate = Attempts == 0 ? 0f : (float)Accepted / Attempts * PercentMultiplier;

            return $"Attempts: {Attempts}. Accepted: {Accepted} ({acceptanceRate:F2}%). Rejected: {Rejected}. No ship placement: {ShipGenerationFailed}. Errors: {Errors}. Negative controls passed: {NegativeControlsPassed}.";
        }

        public string GetReasons()
        {
            if (_reasons.Count == 0)
                return "None";

            List<string> parts = new List<string>();

            foreach (KeyValuePair<string, int> reason in _reasons)
                parts.Add($"{reason.Key}: {reason.Value}");

            return string.Join(" | ", parts);
        }
    }
}