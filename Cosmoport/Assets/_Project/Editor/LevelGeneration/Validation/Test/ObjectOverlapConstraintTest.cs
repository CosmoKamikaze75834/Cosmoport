using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ObjectOverlapConstraintTest
{
    private const float HalfSizeMultiplier = 0.5f;
    private const float PartialOverlapMultiplier = 0.75f;
    private const float NearOverlapMultiplier = 0.99f;
    private const float Clearance = 0.05f;
    private const float HeightOffset = 10f;
    private const float FarOffset = 100f;
    private const float AxisTolerance = 0.00001f;

    private readonly float[] _testAngles = { 0f, 45f, 90f, 135f };

    private readonly ShipOverlapValidator _shipOverlapValidator;
    private readonly ShipObstacleOverlapValidator _shipObstacleOverlapValidator;
    private readonly ObstacleOverlapValidator _obstacleOverlapValidator;
    private readonly LandingPadObstacleOverlapValidator _landingPadObstacleOverlapValidator;

    private readonly ObjectOverlapConstraint _constraint;

    private int _passedTests;
    private int _failedTests;

    public ObjectOverlapConstraintTest()
    {
        ObjectPairChecker pairChecker = new ObjectPairChecker();

        ShipCollisionCenterCalculator centerCalculator = new ShipCollisionCenterCalculator();
        BoxColliderGeometryCalculator boxGeometryCalculator = new BoxColliderGeometryCalculator();

        BoxOverlapChecker boxOverlapChecker = new BoxOverlapChecker();
        CircleBoxDistanceCalculator circleBoxDistanceCalculator = new CircleBoxDistanceCalculator();

        ShipObstacleDistanceCalculator shipObstacleDistanceCalculator = new ShipObstacleDistanceCalculator(centerCalculator, boxGeometryCalculator, circleBoxDistanceCalculator);

        _shipOverlapValidator = new ShipOverlapValidator(centerCalculator, pairChecker);
        _shipObstacleOverlapValidator = new ShipObstacleOverlapValidator(shipObstacleDistanceCalculator, pairChecker, circleBoxDistanceCalculator);
        _obstacleOverlapValidator = new ObstacleOverlapValidator(boxGeometryCalculator, boxOverlapChecker, pairChecker);
        _landingPadObstacleOverlapValidator = new LandingPadObstacleOverlapValidator(boxGeometryCalculator, boxOverlapChecker, pairChecker);

        List<IObjectOverlapValidator> validators = new List<IObjectOverlapValidator>
        {
            _shipOverlapValidator,
            _shipObstacleOverlapValidator,
            _obstacleOverlapValidator,
            _landingPadObstacleOverlapValidator
        };

        _constraint = new ObjectOverlapConstraint(validators);
    }

    [MenuItem("Tools/Cosmoport/Test Object Overlap")]
    private static void Run()
    {
        LevelObjectCatalog catalog = Selection.activeObject as LevelObjectCatalog;

        if (catalog == null)
        {
            Debug.LogError("Select LevelObjectCatalog in the Project window.");
            return;
        }

        ObjectOverlapConstraintTest test = new ObjectOverlapConstraintTest();

        test.RunTests(catalog);
    }

    private void RunTests(LevelObjectCatalog catalog)
    {
        if (catalog.Ships.Count == 0 || catalog.LandingPads.Count == 0 || catalog.Obstacles.Count == 0)
        {
            Debug.LogError("LevelObjectCatalog contains empty prefab collections.");
            return;
        }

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

        Debug.Log($"Object overlap testing completed. Templates: {testedTemplates.Count}. Passed: {_passedTests}. Failed: {_failedTests}.");
    }

    private void TestTemplate(LevelTemplate template, LevelObjectCatalog catalog)
    {
        TestEmptyContext(template);

        TestPairs(template, catalog.Ships, catalog.Ships, _shipOverlapValidator);

        TestPairs(template, catalog.Ships, catalog.Obstacles, _shipObstacleOverlapValidator);

        TestPairs(template, catalog.Obstacles, catalog.Obstacles, _obstacleOverlapValidator);

        TestPairs(template, catalog.LandingPads, catalog.Obstacles, _landingPadObstacleOverlapValidator);

        TestMixedContext(template, catalog);
    }

    private void TestPairs<TFirst, TSecond>(LevelTemplate template, IReadOnlyList<TFirst> firstPrefabs, IReadOnlyList<TSecond> secondPrefabs, IObjectOverlapValidator validator)
        where TFirst : Component
        where TSecond : Component
    {
        foreach (TFirst firstPrefab in firstPrefabs)
        {
            TestShape firstShape = CreateShape(firstPrefab, 0f);

            foreach (TSecond secondPrefab in secondPrefabs)
            {
                foreach (float angle in _testAngles)
                {
                    TestShape secondShape = CreateShape(secondPrefab, angle);

                    TestPair(template, firstShape, secondShape, validator);
                }
            }
        }
    }

    private void TestPair(LevelTemplate template, TestShape firstShape, TestShape secondShape, IObjectOverlapValidator validator)
    {
        string description = $"{template.name} | {validator.GetType().Name} | {firstShape.Prefab.name} | {secondShape.Prefab.name} | Rotation: {secondShape.Angle}";

        Vector3 contactOffset = firstShape.RightSupport + secondShape.RightSupport;

        // Objects have the same horizontal center.
        CheckPair(template, firstShape, secondShape, Vector3.zero, validator, false, $"{description} | Full overlap");

        // Objects partially overlap.
        CheckPair(template, firstShape, secondShape, contactOffset * PartialOverlapMultiplier, validator, false, $"{description} | Partial overlap");

        // Objects slightly overlap near their boundaries.
        CheckPair(template, firstShape, secondShape, contactOffset * NearOverlapMultiplier, validator, false, $"{description} | Near overlap");

        // Objects have a small gap between their boundaries.
        CheckPair(template, firstShape, secondShape, contactOffset + Vector3.right * Clearance, validator, true, $"{description} | Small clearance");

        // Objects are far away from each other.
        CheckPair(template, firstShape, secondShape, contactOffset + Vector3.right * FarOffset, validator, true, $"{description} | No overlap");

        // Objects overlap horizontally but have different heights.
        CheckPair(template, firstShape, secondShape, Vector3.up * HeightOffset, validator, false, $"{description} | Different height");

        // Exact contact without intentional penetration.
        if (secondShape.Angle == 0f)
            CheckPair(template, firstShape, secondShape, contactOffset, validator, false, $"{description} | Exact contact");
    }

    private void CheckPair(LevelTemplate template, TestShape firstShape, TestShape secondShape, Vector3 secondOffset, IObjectOverlapValidator validator, bool expectedResult, string description)
    {
        Vector3 firstCenter = template.transform.position;
        Vector3 secondCenter = firstCenter + secondOffset;

        List<ShipSpawnData> ships = new List<ShipSpawnData>();
        List<LandingPadSpawnData> landingPads = new List<LandingPadSpawnData>();
        List<ObstacleSpawnData> obstacles = new List<ObstacleSpawnData>();

        AddObject(template, firstShape, firstCenter, ships, landingPads, obstacles);
        AddObject(template, secondShape, secondCenter, ships, landingPads, obstacles);

        LevelGenerationContext context = new LevelGenerationContext(template, ships, landingPads, obstacles);

        CheckResult(validator.Validate(context), expectedResult, $"{description} | Individual");

        CheckResult(_constraint.Validate(context), expectedResult, $"{description} | Constraint");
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

    private TestShape CreateShape(Component prefab, float angle)
    {
        if (prefab is Ship ship)
            return CreateShipShape(ship, angle);

        if (prefab is LandingPad landingPad)
        {
            if (landingPad.LandingArea.TryGetComponent(out BoxCollider collider) == false)
                throw new InvalidOperationException($"Landing pad collider not found: {prefab.name}");

            return CreateBoxShape(prefab, collider, 0f);
        }

        if (prefab is Obstacle obstacle)
            return CreateBoxShape(prefab, obstacle.Collider, angle);

        throw new InvalidOperationException($"Unsupported prefab type: {prefab.name}");
    }

    private TestShape CreateShipShape(Ship ship, float angle)
    {
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.up);

        Vector3 centerOffset = ship.CollisionArea.transform.position - ship.transform.position;

        centerOffset = rotation * centerOffset;

        float radius = ship.CollisionArea.Radius;

        Vector3 rightSupport = Vector3.right * radius;

        return new TestShape(ship, centerOffset, rightSupport, angle);
    }

    private TestShape CreateBoxShape(Component prefab, BoxCollider collider, float angle)
    {
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.up);

        Vector3 colliderCenter = collider.transform.TransformPoint(collider.center);

        Vector3 centerOffset = rotation * (colliderCenter - prefab.transform.position);

        Vector3 halfSize = collider.size * HalfSizeMultiplier;

        Vector3 rightExtent = rotation * collider.transform.TransformVector(Vector3.right * halfSize.x);

        Vector3 upExtent = rotation * collider.transform.TransformVector(Vector3.up * halfSize.y);

        Vector3 forwardExtent = rotation * collider.transform.TransformVector(Vector3.forward * halfSize.z);

        Vector3 rightSupport = GetRightSupport(rightExtent) + GetRightSupport(upExtent) + GetRightSupport(forwardExtent);

        rightSupport.y = 0f;

        return new TestShape(prefab, centerOffset, rightSupport, angle);
    }

    private Vector3 GetRightSupport(Vector3 extent)
    {
        if (extent.x > AxisTolerance)
            return extent;

        if (extent.x < -AxisTolerance)
            return -extent;

        return Vector3.zero;
    }

    private void TestEmptyContext(LevelTemplate template)
    {
        LevelGenerationContext context = new LevelGenerationContext(template, Array.Empty<ShipSpawnData>(), Array.Empty<LandingPadSpawnData>(), Array.Empty<ObstacleSpawnData>());

        CheckResult(_shipOverlapValidator.Validate(context), true, $"{template.name} | ShipOverlapValidator | Empty");

        CheckResult(_shipObstacleOverlapValidator.Validate(context), true, $"{template.name} | ShipObstacleOverlapValidator | Empty");

        CheckResult(_obstacleOverlapValidator.Validate(context), true, $"{template.name} | ObstacleOverlapValidator | Empty");

        CheckResult(_landingPadObstacleOverlapValidator.Validate(context), true, $"{template.name} | LandingPadObstacleOverlapValidator | Empty");

        CheckResult(_constraint.Validate(context), true, $"{template.name} | ObjectOverlapConstraint | Empty");
    }

    private void TestMixedContext(LevelTemplate template, LevelObjectCatalog catalog)
    {
        TestShape shipShape = CreateShape(catalog.Ships[0], 0f);
        TestShape landingPadShape = CreateShape(catalog.LandingPads[0], 0f);
        TestShape obstacleShape = CreateShape(catalog.Obstacles[0], 45f);

        Vector3 origin = template.transform.position;

        List<ShipSpawnData> ships = new List<ShipSpawnData>();
        List<LandingPadSpawnData> landingPads = new List<LandingPadSpawnData>();
        List<ObstacleSpawnData> obstacles = new List<ObstacleSpawnData>();

        AddObject(template, shipShape, origin, ships, landingPads, obstacles);
        AddObject(template, landingPadShape, origin + Vector3.right * FarOffset, ships, landingPads, obstacles);
        AddObject(template, obstacleShape, origin - Vector3.right * FarOffset, ships, landingPads, obstacles);

        LevelGenerationContext validContext = new LevelGenerationContext(template, ships, landingPads, obstacles);

        CheckResult(_constraint.Validate(validContext), true, $"{template.name} | Mixed context | No overlap");

        obstacles.Clear();

        AddObject(template, obstacleShape, origin, ships, landingPads, obstacles);

        LevelGenerationContext invalidContext = new LevelGenerationContext(template, ships, landingPads, obstacles);

        CheckResult(_constraint.Validate(invalidContext), false, $"{template.name} | Mixed context | Overlap");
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
        public Vector3 RightSupport { get; }
        public float Angle { get; }

        public TestShape(Component prefab, Vector3 centerOffset, Vector3 rightSupport, float angle)
        {
            Prefab = prefab;
            CenterOffset = centerOffset;
            RightSupport = rightSupport;
            Angle = angle;
        }
    }
}
