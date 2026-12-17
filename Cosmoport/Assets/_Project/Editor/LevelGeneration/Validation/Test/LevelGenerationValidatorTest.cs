using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LevelGenerationValidatorTest
{
    private const float HalfSizeMultiplier = 0.5f;
    private const float SpacingMultiplier = 4f;
    private const float MapSizeMultiplier = 8f;
    private const float OutsideMultiplier = 6f;
    private const float MapHeight = 1f;
    private const float SpacingPadding = 1f;

    private readonly ObjectDistanceConfig _distanceConfig;
    private readonly List<ILevelGenerationConstraint> _constraints;
    private readonly LevelGenerationValidator _validator;

    private int _passedTests;
    private int _failedTests;

    [Flags]
    private enum Violation
    {
        None = 0,
        Bounds = 1,
        Overlap = 2,
        Distance = 4,
        ShipSpawn = 8,
        Balance = 16
    }

    private readonly Violation[] _constraintTypes =
    {
        Violation.Bounds,
        Violation.Overlap,
        Violation.Distance,
        Violation.ShipSpawn,
        Violation.Balance
    };

    public LevelGenerationValidatorTest(ObjectDistanceConfig distanceConfig)
    {
        _distanceConfig = distanceConfig;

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
            new ShipPadBalanceConstraint()
        };
    }

    [MenuItem("Tools/Cosmoport/Test Level Generation Validator")]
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
            Debug.LogError("Select LevelObjectCatalog.");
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

        LevelGenerationValidatorTest test = new LevelGenerationValidatorTest(distanceConfig);

        test.RunTests(catalog);
    }

    private void RunTests(LevelObjectCatalog catalog)
    {
        if (catalog.Obstacles.Count == 0)
        {
            Debug.LogError("Obstacle collection is empty.");
            return;
        }

        if (_distanceConfig.MinShipObstacleDistance <= 0f || _distanceConfig.MinLandingPadObstacleDistance <= 0f)
        {
            Debug.LogError("Minimum distances must be positive for these test scenarios.");
            return;
        }

        List<Ship> ships = new List<Ship>();
        List<LandingPad> landingPads = new List<LandingPad>();

        FindMatchingPrefabs(catalog, ships, landingPads);

        if (ships.Count < 2)
        {
            Debug.LogError("At least two matching ship and landing pad colors are required.");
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

            TestTemplate(config.Template, ships[0], ships[1], landingPads[0], landingPads[1], catalog.Obstacles[0]);
        }

        if (testedTemplates.Count == 0)
        {
            Debug.LogError("No level templates found.");
            return;
        }

        Debug.Log($"Level generation validator testing completed. Templates: {testedTemplates.Count}. Passed: {_passedTests}. Failed: {_failedTests}.");
    }

    private void FindMatchingPrefabs(LevelObjectCatalog catalog, List<Ship> ships, List<LandingPad> landingPads)
    {
        HashSet<ShipType> addedTypes = new HashSet<ShipType>();

        foreach (Ship ship in catalog.Ships)
        {
            if (addedTypes.Contains(ship.ShipType))
                continue;

            foreach (LandingPad landingPad in catalog.LandingPads)
            {
                if (ship.ShipType != landingPad.ShipType)
                    continue;

                ships.Add(ship);
                landingPads.Add(landingPad);

                addedTypes.Add(ship.ShipType);

                break;
            }
        }
    }

    private void TestTemplate(LevelTemplate sourceTemplate, Ship firstShip, Ship secondShip, LandingPad firstPad, LandingPad secondPad, Obstacle obstacle)
    {
        LevelTemplate template = UnityEngine.Object.Instantiate(sourceTemplate);

        GameObject fixture = new GameObject("TemporaryValidationTest");

        try
        {
            template.gameObject.SetActive(false);
            fixture.SetActive(false);

            float spacing = CalculateSpacing(firstShip, secondShip, firstPad, secondPad, obstacle);

            Vector3 origin = template.transform.position;

            BoxCollider mapCollider = fixture.AddComponent<BoxCollider>();

            mapCollider.center = origin;
            mapCollider.size = new Vector3(spacing * MapSizeMultiplier, MapHeight, spacing * MapSizeMultiplier);

            SetMapCollider(template.MapBounds, mapCollider);

            TestScenarios(template, firstShip, secondShip, firstPad, secondPad, obstacle, origin, spacing);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(template.gameObject);
            UnityEngine.Object.DestroyImmediate(fixture);
        }
    }

    private void TestScenarios(LevelTemplate template, Ship firstShip, Ship secondShip, LandingPad firstPad, LandingPad secondPad, Obstacle obstacle, Vector3 origin, float spacing)
    {
        Vector3 firstShipCenter = origin;
        Vector3 secondShipCenter = origin - Vector3.forward * spacing;

        Vector3 firstPadCenter = origin - Vector3.right * spacing;
        Vector3 secondPadCenter = origin + Vector3.forward * spacing;

        Vector3 obstacleCenter = origin + Vector3.right * spacing;

        ShipSpawnData firstShipData = CreateShipData(template, firstShip, firstShipCenter);
        ShipSpawnData secondShipData = CreateShipData(template, secondShip, secondShipCenter);

        LandingPadSpawnData firstPadData = CreateLandingPadData(template, firstPad, firstPadCenter);
        LandingPadSpawnData secondPadData = CreateLandingPadData(template, secondPad, secondPadCenter);

        ObstacleSpawnData obstacleData = CreateObstacleData(template, obstacle, obstacleCenter);

        ShipSpawnData[] ships = { firstShipData, secondShipData };

        LandingPadSpawnData[] landingPads = { firstPadData, secondPadData };

        ObstacleSpawnData[] obstacles = { obstacleData };

        // 1. All constraints are satisfied.
        Check(template, ships, landingPads, obstacles, Violation.None, "Valid context");

        // 2. Ship outside the map.
        Vector3 outsideCenter = origin + Vector3.right * spacing * OutsideMultiplier;

        ShipSpawnData outsideShip = CreateShipData(template, firstShip, outsideCenter);

        Check(template, new ShipSpawnData[] { outsideShip, secondShipData }, landingPads, obstacles, Violation.Bounds, "Outside map");

        // 3. Two ships overlap.
        ShipSpawnData overlappingShip = CreateShipData(template, secondShip, firstShipCenter);

        Check(template, new ShipSpawnData[] { firstShipData, overlappingShip }, landingPads, obstacles, Violation.Overlap, "Ship overlap");

        // 4. Insufficient ship-obstacle distance.
        Vector3 obstacleSupport = CalculateRightSupport(obstacle.Collider);

        float shipGap = _distanceConfig.MinShipObstacleDistance * HalfSizeMultiplier;

        Vector3 closeObstacleCenter = firstShipCenter + obstacleSupport + Vector3.right * (firstShip.CollisionArea.Radius + shipGap);

        ObstacleSpawnData closeObstacle = CreateObstacleData(template, obstacle, closeObstacleCenter);

        Check(template, ships, landingPads, new ObstacleSpawnData[] { closeObstacle }, Violation.Distance, "Insufficient ship-obstacle distance");

        // 5. Insufficient landing pad-obstacle distance.
        Vector3 padSupport = CalculateRightSupport(GetPadCollider(firstPad));

        float padGap = _distanceConfig.MinLandingPadObstacleDistance * HalfSizeMultiplier;

        Vector3 obstacleNearPadCenter = firstPadCenter + padSupport + obstacleSupport + Vector3.right * padGap;

        ObstacleSpawnData obstacleNearPad = CreateObstacleData(template, obstacle, obstacleNearPadCenter);

        Check(template, ships, landingPads, new ObstacleSpawnData[] { obstacleNearPad }, Violation.Distance, "Insufficient landing pad-obstacle distance");

        // 6. Ship overlaps its own landing pad.
        ShipSpawnData shipOnOwnPad = CreateShipData(template, firstShip, firstPadCenter);

        Check(template, new ShipSpawnData[] { shipOnOwnPad, secondShipData }, landingPads, obstacles, Violation.ShipSpawn, "Ship on matching landing pad");

        // 7. Missing ship for one landing pad.
        Check(template, new ShipSpawnData[] { firstShipData }, landingPads, obstacles, Violation.Balance, "Invalid ship-pad balance");

        // 8. Multiple violations simultaneously.
        Check(template, new ShipSpawnData[] { outsideShip }, landingPads, obstacles, Violation.Bounds | Violation.Balance, "Multiple violations");

        // 9. Ship overlaps a different-color landing pad.
        ShipSpawnData shipOnDifferentPad = CreateShipData(template, firstShip, secondPadCenter);

        Check(template, new ShipSpawnData[] { shipOnDifferentPad, secondShipData }, landingPads, obstacles, Violation.None, "Different color landing pad allowed");
    }

    private void Check(LevelTemplate template, IReadOnlyList<ShipSpawnData> ships, IReadOnlyList<LandingPadSpawnData> landingPads, IReadOnlyList<ObstacleSpawnData> obstacles, Violation expectedViolations, string description)
    {
        LevelGenerationContext context = new LevelGenerationContext(template, ships, landingPads, obstacles);

        bool passed = true;

        for (int i = 0; i < _constraints.Count; i++)
        {
            ILevelGenerationConstraint constraint = _constraints[i];

            bool expectedResult = (expectedViolations & _constraintTypes[i]) == Violation.None;

            bool actualResult = constraint.Validate(context);

            if (actualResult == expectedResult)
                continue;

            passed = false;

            Debug.LogError($"{template.name} | {description} | {constraint.GetType().Name}. Expected: {expectedResult}. Actual: {actualResult}.");
        }

        bool expectedValidation = expectedViolations == Violation.None;

        bool actualValidation = _validator.Validate(context);

        if (actualValidation != expectedValidation)
        {
            passed = false;

            Debug.LogError($"{template.name} | {description} | LevelGenerationValidator. Expected: {expectedValidation}. Actual: {actualValidation}.");
        }

        if (passed)
        {
            _passedTests++;
            return;
        }

        _failedTests++;
    }

    private ShipSpawnData CreateShipData(LevelTemplate template, Ship ship, Vector3 worldCenter)
    {
        Vector3 centerOffset = ship.CollisionArea.transform.position - ship.transform.position;

        Vector3 worldPosition = worldCenter - centerOffset;

        Vector3 localPosition = template.transform.InverseTransformPoint(worldPosition);

        Quaternion localRotation = Quaternion.Inverse(template.transform.rotation) * ship.transform.rotation;

        return new ShipSpawnData(ship, localPosition, localRotation);
    }

    private LandingPadSpawnData CreateLandingPadData(LevelTemplate template, LandingPad landingPad, Vector3 worldCenter)
    {
        BoxCollider collider = GetPadCollider(landingPad);

        Vector3 colliderCenter = collider.transform.TransformPoint(collider.center);

        Vector3 centerOffset = colliderCenter - landingPad.transform.position;

        Vector3 localPosition = template.transform.InverseTransformPoint(worldCenter - centerOffset);

        return new LandingPadSpawnData(landingPad, localPosition);
    }

    private ObstacleSpawnData CreateObstacleData(LevelTemplate template, Obstacle obstacle, Vector3 worldCenter)
    {
        BoxCollider collider = obstacle.Collider;

        Vector3 colliderCenter = collider.transform.TransformPoint(collider.center);

        Vector3 centerOffset = colliderCenter - obstacle.transform.position;

        Vector3 localPosition = template.transform.InverseTransformPoint(worldCenter - centerOffset);

        Quaternion localRotation = Quaternion.Inverse(template.transform.rotation) * obstacle.transform.rotation;

        return new ObstacleSpawnData(obstacle, localPosition, localRotation);
    }

    private BoxCollider GetPadCollider(LandingPad landingPad)
    {
        if (landingPad.LandingArea.TryGetComponent(out BoxCollider collider) == false)
            throw new InvalidOperationException($"Landing pad collider not found: {landingPad.name}");

        return collider;
    }

    private float CalculateSpacing(Ship firstShip, Ship secondShip, LandingPad firstPad, LandingPad secondPad, Obstacle obstacle)
    {
        float maxExtent = Mathf.Max(firstShip.CollisionArea.Radius, secondShip.CollisionArea.Radius);

        maxExtent = Mathf.Max(maxExtent, CalculateBoxExtent(GetPadCollider(firstPad)));
        maxExtent = Mathf.Max(maxExtent, CalculateBoxExtent(GetPadCollider(secondPad)));
        maxExtent = Mathf.Max(maxExtent, CalculateBoxExtent(obstacle.Collider));

        float maxDistance = Mathf.Max(_distanceConfig.MinShipObstacleDistance, _distanceConfig.MinLandingPadObstacleDistance);

        return (maxExtent + maxDistance + SpacingPadding) * SpacingMultiplier;
    }

    private float CalculateBoxExtent(BoxCollider collider)
    {
        Vector3 halfSize = collider.size * HalfSizeMultiplier;

        Vector3 right = collider.transform.TransformVector(Vector3.right * halfSize.x);
        Vector3 up = collider.transform.TransformVector(Vector3.up * halfSize.y);
        Vector3 forward = collider.transform.TransformVector(Vector3.forward * halfSize.z);

        return right.magnitude + up.magnitude + forward.magnitude;
    }

    private Vector3 CalculateRightSupport(BoxCollider collider)
    {
        Vector3 halfSize = collider.size * HalfSizeMultiplier;

        Vector3 right = collider.transform.TransformVector(Vector3.right * halfSize.x);
        Vector3 up = collider.transform.TransformVector(Vector3.up * halfSize.y);
        Vector3 forward = collider.transform.TransformVector(Vector3.forward * halfSize.z);

        Vector3 support = GetRightSupport(right) + GetRightSupport(up) + GetRightSupport(forward);

        support.y = 0f;

        return support;
    }

    private Vector3 GetRightSupport(Vector3 extent)
    {
        if (extent.x > 0f)
            return extent;

        if (extent.x < 0f)
            return -extent;

        return Vector3.zero;
    }

    private void SetMapCollider(MapBounds mapBounds, BoxCollider collider)
    {
        SerializedObject serializedObject = new SerializedObject(mapBounds);

        SerializedProperty property = serializedObject.FindProperty("_colliders");

        if (property == null)
            throw new InvalidOperationException("MapBounds._colliders field not found.");

        property.arraySize = 1;

        property.GetArrayElementAtIndex(0).objectReferenceValue = collider;

        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }
}