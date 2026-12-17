using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ObjectDistanceConstraintTest
{
    private const float HalfSizeMultiplier = 0.5f;
    private const float DistanceStep = 0.01f;
    private const float DistanceTolerance = 0.0001f;
    private const float HeightOffset = 10f;
    private const float FarDistance = 10f;
    private const float ZeroDistance = 0f;

    private readonly float[] _testAngles = { 0f, 45f, 90f, 135f };

    private readonly Vector3[] _testDirections =
    {
        Vector3.right,
        Vector3.forward,
        (Vector3.right + Vector3.forward).normalized
    };

    private readonly ObjectDistanceConfig _distanceConfig;
    private readonly ObjectDistanceConstraint _constraint;

    private readonly ShipObstacleDistanceValidator _shipDistanceValidator;
    private readonly LandingPadObstacleDistanceValidator _landingPadDistanceValidator;

    private readonly ShipObstacleDistanceCalculator _shipDistanceCalculator;
    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;
    private readonly BoxDistanceCalculator _boxDistanceCalculator;

    private int _passedTests;
    private int _failedTests;

    public ObjectDistanceConstraintTest(ObjectDistanceConfig distanceConfig)
    {
        _distanceConfig = distanceConfig;

        ObjectPairChecker pairChecker = new ObjectPairChecker();

        ShipCollisionCenterCalculator centerCalculator = new ShipCollisionCenterCalculator();
        CircleBoxDistanceCalculator circleBoxDistanceCalculator = new CircleBoxDistanceCalculator();
        BoxOverlapChecker boxOverlapChecker = new BoxOverlapChecker();

        _boxGeometryCalculator = new BoxColliderGeometryCalculator();

        _shipDistanceCalculator = new ShipObstacleDistanceCalculator(centerCalculator, _boxGeometryCalculator, circleBoxDistanceCalculator);

        _boxDistanceCalculator = new BoxDistanceCalculator(boxOverlapChecker, circleBoxDistanceCalculator);

        _shipDistanceValidator = new ShipObstacleDistanceValidator(pairChecker, distanceConfig, _shipDistanceCalculator);

        _landingPadDistanceValidator = new LandingPadObstacleDistanceValidator(_boxGeometryCalculator, pairChecker, _boxDistanceCalculator, distanceConfig);

        List<IObjectDistanceValidator> validators = new List<IObjectDistanceValidator>
        {
            _shipDistanceValidator,
            _landingPadDistanceValidator
        };

        _constraint = new ObjectDistanceConstraint(validators);
    }

    [MenuItem("Tools/Cosmoport/Test Object Distance")]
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
            string[] configGuids = AssetDatabase.FindAssets("t:ObjectDistanceConfig");

            if (configGuids.Length != 1)
            {
                Debug.LogError("Select LevelObjectCatalog and ObjectDistanceConfig together.");
                return;
            }

            string path = AssetDatabase.GUIDToAssetPath(configGuids[0]);

            distanceConfig = AssetDatabase.LoadAssetAtPath<ObjectDistanceConfig>(path);
        }

        if (distanceConfig == null)
        {
            Debug.LogError("ObjectDistanceConfig not found.");
            return;
        }

        ObjectDistanceConstraintTest test = new ObjectDistanceConstraintTest(distanceConfig);

        test.RunTests(catalog);
    }

    private void RunTests(LevelObjectCatalog catalog)
    {
        if (catalog.Ships.Count == 0 || catalog.LandingPads.Count == 0 || catalog.Obstacles.Count == 0)
        {
            Debug.LogError("LevelObjectCatalog contains empty prefab collections.");
            return;
        }

        Debug.Log($"Minimum distances | Ship: {_distanceConfig.MinShipObstacleDistance} | Landing pad: {_distanceConfig.MinLandingPadObstacleDistance}");

        string[] configGuids = AssetDatabase.FindAssets("t:LevelGenerationConfig");

        HashSet<LevelTemplate> testedTemplates = new HashSet<LevelTemplate>();

        foreach (string guid in configGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            LevelGenerationConfig config = AssetDatabase.LoadAssetAtPath<LevelGenerationConfig>(path);

            if (config == null || config.Template == null)
                continue;

            if (testedTemplates.Add(config.Template) == false)
                continue;

            TestTemplate(config.Template, catalog);
        }

        if (testedTemplates.Count == 0)
        {
            Debug.LogError("No level templates found.");
            return;
        }

        Debug.Log($"Object distance testing completed. Templates: {testedTemplates.Count}. Passed: {_passedTests}. Failed: {_failedTests}.");
    }

    private void TestTemplate(LevelTemplate template, LevelObjectCatalog catalog)
    {
        TestEmptyContext(template);

        TestPairs(template, catalog.Ships, catalog.Obstacles, _shipDistanceValidator, _distanceConfig.MinShipObstacleDistance);

        TestPairs(template, catalog.LandingPads, catalog.Obstacles, _landingPadDistanceValidator, _distanceConfig.MinLandingPadObstacleDistance);
    }

    private void TestPairs<T>(LevelTemplate template, IReadOnlyList<T> firstPrefabs, IReadOnlyList<Obstacle> obstacles, IObjectDistanceValidator validator, float minDistance) where T : Component
    {
        if (minDistance < ZeroDistance || float.IsNaN(minDistance) || float.IsInfinity(minDistance))
            throw new InvalidOperationException("Invalid minimum distance.");

        foreach (T firstPrefab in firstPrefabs)
        {
            foreach (Obstacle obstacle in obstacles)
            {
                foreach (float angle in _testAngles)
                {
                    foreach (Vector3 direction in _testDirections)
                    {
                        TestShape firstShape = CreateShape(firstPrefab, 0f, direction);
                        TestShape obstacleShape = CreateShape(obstacle, angle, direction);

                        TestDistances(template, firstShape, obstacleShape, direction, validator, minDistance);
                    }
                }
            }
        }
    }

    private void TestDistances(LevelTemplate template, TestShape firstShape, TestShape obstacleShape, Vector3 direction, IObjectDistanceValidator validator, float minDistance)
    {
        string description = $"{template.name} | {validator.GetType().Name} | {firstShape.Prefab.name} | {obstacleShape.Prefab.name} | Rotation: {obstacleShape.Angle} | Direction: {direction}";

        Vector3 contactOffset = firstShape.Support + obstacleShape.Support;

        float distanceStep = Mathf.Min(DistanceStep, minDistance * HalfSizeMultiplier);

        // Distance greater than the minimum.
        CheckPair(template, firstShape, obstacleShape, contactOffset + direction * (minDistance + FarDistance), validator, minDistance + FarDistance, true, $"{description} | Above minimum");

        // Distance equal to the minimum.
        CheckPair(template, firstShape, obstacleShape, contactOffset + direction * minDistance, validator, minDistance, true, $"{description} | Exact minimum");

        if (minDistance > ZeroDistance)
        {
            // Distance slightly greater than the minimum.
            CheckPair(template, firstShape, obstacleShape, contactOffset + direction * (minDistance + distanceStep), validator, minDistance + distanceStep, true, $"{description} | Slightly above minimum");

            // Distance slightly less than the minimum.
            CheckPair(template, firstShape, obstacleShape, contactOffset + direction * (minDistance - distanceStep), validator, minDistance - distanceStep, false, $"{description} | Slightly below minimum");

            // Distance significantly less than the minimum.
            CheckPair(template, firstShape, obstacleShape, contactOffset + direction * (minDistance * HalfSizeMultiplier), validator, minDistance * HalfSizeMultiplier, false, $"{description} | Below minimum");
        }

        bool zeroDistanceAllowed = minDistance == ZeroDistance;

        // Objects touch.
        CheckPair(template, firstShape, obstacleShape, contactOffset, validator, ZeroDistance, zeroDistanceAllowed, $"{description} | Contact");

        // Objects overlap.
        CheckPair(template, firstShape, obstacleShape, Vector3.zero, validator, ZeroDistance, zeroDistanceAllowed, $"{description} | Overlap");

        // Different heights with sufficient horizontal distance.
        CheckPair(template, firstShape, obstacleShape, contactOffset + direction * (minDistance + FarDistance) + Vector3.up * HeightOffset, validator, minDistance + FarDistance, true, $"{description} | Different height valid");

        // Different heights with horizontal overlap.
        CheckPair(template, firstShape, obstacleShape, Vector3.up * HeightOffset, validator, ZeroDistance, zeroDistanceAllowed, $"{description} | Different height overlap");
    }

    private void CheckPair(LevelTemplate template, TestShape firstShape, TestShape obstacleShape, Vector3 obstacleOffset, IObjectDistanceValidator validator, float expectedDistance, bool expectedResult, string description)
    {
        Vector3 firstCenter = template.transform.position;
        Vector3 obstacleCenter = firstCenter + obstacleOffset;

        List<ShipSpawnData> ships = new List<ShipSpawnData>();
        List<LandingPadSpawnData> landingPads = new List<LandingPadSpawnData>();
        List<ObstacleSpawnData> obstacles = new List<ObstacleSpawnData>();

        AddObject(template, firstShape, firstCenter, ships, landingPads, obstacles);
        AddObject(template, obstacleShape, obstacleCenter, ships, landingPads, obstacles);

        LevelGenerationContext context = new LevelGenerationContext(template, ships, landingPads, obstacles);

        float actualDistance = CalculateActualDistance(context);

        CheckDistance(actualDistance, expectedDistance, $"{description} | Distance");

        string resultDescription = $"{description} | Actual distance: {actualDistance:G9} | Expected distance: {expectedDistance:G9}";

        CheckResult(validator.Validate(context), expectedResult, $"{resultDescription} | Individual");

        CheckResult(_constraint.Validate(context), expectedResult, $"{resultDescription} | Constraint");
    }

    private float CalculateActualDistance(LevelGenerationContext context)
    {
        ObstacleSpawnData obstacle = context.Obstacles[0];

        if (context.Ships.Count > 0)
            return _shipDistanceCalculator.Calculate(context.Template, context.Ships[0], obstacle);

        LandingPadSpawnData landingPad = context.LandingPads[0];

        if (_boxGeometryCalculator.TryCalculateLandingPadGeometry(context.Template, landingPad, out BoxColliderGeometry landingPadGeometry) == false)
            throw new InvalidOperationException("Cannot calculate landing pad geometry.");

        BoxColliderGeometry obstacleGeometry = _boxGeometryCalculator.Calculate(context.Template, obstacle.Prefab.Collider, obstacle.Prefab.transform, obstacle.Position, obstacle.Rotation);

        return _boxDistanceCalculator.Calculate(landingPadGeometry, obstacleGeometry);
    }

    private TestShape CreateShape(Component prefab, float angle, Vector3 direction)
    {
        if (prefab is Ship ship)
            return CreateShipShape(ship, angle, direction);

        if (prefab is LandingPad landingPad)
        {
            if (landingPad.LandingArea.TryGetComponent(out BoxCollider collider) == false)
                throw new InvalidOperationException($"Landing pad collider not found: {prefab.name}");

            return CreateBoxShape(prefab, collider, 0f, direction);
        }

        if (prefab is Obstacle obstacle)
            return CreateBoxShape(prefab, obstacle.Collider, angle, direction);

        throw new InvalidOperationException($"Unsupported prefab type: {prefab.name}");
    }

    private TestShape CreateShipShape(Ship ship, float angle, Vector3 direction)
    {
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.up);

        Vector3 centerOffset = ship.CollisionArea.transform.position - ship.transform.position;

        centerOffset = rotation * centerOffset;

        float radius = ship.CollisionArea.Radius;

        Vector3 support = direction * radius;

        return new TestShape(ship, centerOffset, support, angle);
    }

    private TestShape CreateBoxShape(Component prefab, BoxCollider collider, float angle, Vector3 direction)
    {
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.up);

        Vector3 colliderCenter = collider.transform.TransformPoint(collider.center);

        Vector3 centerOffset = rotation * (colliderCenter - prefab.transform.position);

        Vector3 halfSize = collider.size * HalfSizeMultiplier;

        Vector3 rightExtent = rotation * collider.transform.TransformVector(Vector3.right * halfSize.x);

        Vector3 upExtent = rotation * collider.transform.TransformVector(Vector3.up * halfSize.y);

        Vector3 forwardExtent = rotation * collider.transform.TransformVector(Vector3.forward * halfSize.z);

        Vector3 support = GetSupport(rightExtent, direction) + GetSupport(upExtent, direction) + GetSupport(forwardExtent, direction);

        support.y = 0f;

        return new TestShape(prefab, centerOffset, support, angle);
    }

    private Vector3 GetSupport(Vector3 extent, Vector3 direction)
    {
        float projection = Vector3.Dot(extent, direction);

        if (projection > ZeroDistance)
            return extent;

        if (projection < ZeroDistance)
            return -extent;

        return Vector3.zero;
    }

    private void AddObject(LevelTemplate template, TestShape shape, Vector3 worldCenter, List<ShipSpawnData> ships, List<LandingPadSpawnData> landingPads, List<ObstacleSpawnData> obstacles)
    {
        Vector3 worldPosition = worldCenter - shape.CenterOffset;

        Vector3 localPosition = template.transform.InverseTransformPoint(worldPosition);

        Quaternion worldRotation = Quaternion.AngleAxis(shape.Angle, Vector3.up) * shape.Prefab.transform.rotation;

        Quaternion localRotation = Quaternion.Inverse(template.transform.rotation) * worldRotation;

        if (shape.Prefab is Ship ship)
        {
            ships.Add(new ShipSpawnData(ship, localPosition, localRotation));
            return;
        }

        if (shape.Prefab is LandingPad landingPad)
        {
            landingPads.Add(new LandingPadSpawnData(landingPad, localPosition));
            return;
        }

        if (shape.Prefab is Obstacle obstacle)
        {
            obstacles.Add(new ObstacleSpawnData(obstacle, localPosition, localRotation));
            return;
        }

        throw new InvalidOperationException($"Unsupported prefab type: {shape.Prefab.name}");
    }

    private void TestEmptyContext(LevelTemplate template)
    {
        LevelGenerationContext context = new LevelGenerationContext(template, Array.Empty<ShipSpawnData>(), Array.Empty<LandingPadSpawnData>(), Array.Empty<ObstacleSpawnData>());

        CheckResult(_shipDistanceValidator.Validate(context), true, $"{template.name} | ShipObstacleDistanceValidator | Empty");

        CheckResult(_landingPadDistanceValidator.Validate(context), true, $"{template.name} | LandingPadObstacleDistanceValidator | Empty");

        CheckResult(_constraint.Validate(context), true, $"{template.name} | ObjectDistanceConstraint | Empty");
    }

    private void CheckDistance(float actualDistance, float expectedDistance, string description)
    {
        float difference = Mathf.Abs(actualDistance - expectedDistance);

        if (difference <= DistanceTolerance)
        {
            _passedTests++;
            return;
        }

        _failedTests++;

        Debug.LogError($"{description}. Expected: {expectedDistance:G9}. Actual: {actualDistance:G9}. Difference: {difference:G9}.");
    }

    private void CheckResult(bool actualResult, bool expectedResult, string description)
    {
        if (actualResult == expectedResult)
        {
            _passedTests++;
            return;
        }

        _failedTests++;

        Debug.LogError($"{description}. Expected: {expectedResult}. Actual: {actualResult}.");
    }

    private class TestShape
    {
        public Component Prefab { get; }
        public Vector3 CenterOffset { get; }
        public Vector3 Support { get; }
        public float Angle { get; }

        public TestShape(Component prefab, Vector3 centerOffset, Vector3 support, float angle)
        {
            Prefab = prefab;
            CenterOffset = centerOffset;
            Support = support;
            Angle = angle;
        }
    }
}