using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LevelBoundsConstraintTest
{
    private const float OutsideOffset = 10000f;
    private const float FixturePadding = 1f;
    private const float FixtureSizeMultiplier = 2f;
    private const float PartialExtentMultiplier = 0.5f;
    private const float FixtureHeight = 1f;

    private readonly float[] _testAngles = { 0f, 45f, 90f, 135f };

    private readonly LevelBoundsConstraint _constraint;
    private readonly ShipCollisionCenterCalculator _centerCalculator;
    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;

    private int _passedTests;
    private int _failedTests;

    public LevelBoundsConstraintTest()
    {
        BoxBoundsValidator boxBoundsValidator = new BoxBoundsValidator();

        _centerCalculator = new ShipCollisionCenterCalculator();
        _boxGeometryCalculator = new BoxColliderGeometryCalculator();

        List<ILevelBoundsValidator> validators = new List<ILevelBoundsValidator>
        {
            new ShipBoundsValidator(_centerCalculator),
            new LandingPadBoundsValidator(boxBoundsValidator),
            new ObstacleBoundsValidator(boxBoundsValidator)
        };

        _constraint = new LevelBoundsConstraint(validators);
    }

    [MenuItem("Tools/Cosmoport/Test Level Bounds")]
    private static void Run()
    {
        LevelObjectCatalog catalog = Selection.activeObject as LevelObjectCatalog;

        if (catalog == null)
        {
            Debug.LogError("Select LevelObjectCatalog in the Project window.");
            return;
        }

        LevelBoundsConstraintTest test = new LevelBoundsConstraintTest();
        test.RunTests(catalog);
    }

    private void RunTests(LevelObjectCatalog catalog)
    {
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
            TestAdditionalCases(config.Template, catalog);
        }

        Debug.Log($"Level bounds testing completed. Templates: {testedTemplates.Count}. Passed: {_passedTests}. Failed: {_failedTests}.");
    }

    private void TestTemplate(LevelTemplate template, LevelObjectCatalog catalog)
    {
        TestObjects(template, catalog.Ships, template.ShipSpawnPoints, CreateShipContext);
        TestObjects(template, catalog.LandingPads, template.LandingPadPoints, CreateLandingPadContext);
        TestObjects(template, catalog.Obstacles, template.ObstaclePoints, CreateObstacleContext);
    }

    private void TestObjects<T>(LevelTemplate template, IReadOnlyList<T> prefabs, IReadOnlyList<Transform> points, Func<LevelTemplate, T, Vector3, LevelGenerationContext> contextCreator) where T : Component
    {
        if (prefabs.Count == 0 || points.Count == 0)
        {
            Debug.LogWarning($"{template.name}: no prefabs or spawn points for {typeof(T).Name}.");
            return;
        }

        foreach (T prefab in prefabs)
        {
            foreach (Transform point in points)
            {
                Vector3 insidePosition = template.transform.InverseTransformPoint(point.position);

                LevelGenerationContext insideContext = contextCreator(template, prefab, insidePosition);

                Check(insideContext, true, $"{template.name} | {prefab.name} | {point.name} | Inside");

                Vector3 outsideWorldPosition = point.position + Vector3.right * OutsideOffset;
                Vector3 outsidePosition = template.transform.InverseTransformPoint(outsideWorldPosition);

                LevelGenerationContext outsideContext = contextCreator(template, prefab, outsidePosition);

                Check(outsideContext, false, $"{template.name} | {prefab.name} | {point.name} | Outside");
            }
        }
    }

    private void TestAdditionalCases(LevelTemplate sourceTemplate, LevelObjectCatalog catalog)
    {
        LevelTemplate template = UnityEngine.Object.Instantiate(sourceTemplate);
        GameObject fixture = new GameObject("TemporaryBoundsTest");

        try
        {
            template.gameObject.SetActive(false);
            fixture.SetActive(false);

            BoxCollider firstCollider = fixture.AddComponent<BoxCollider>();
            BoxCollider secondCollider = fixture.AddComponent<BoxCollider>();

            foreach (Ship prefab in catalog.Ships)
            {
                foreach (float angle in _testAngles)
                {
                    Quaternion rotation = GetLocalRotation(template, prefab.transform, angle);

                    ShipSpawnData ship = new ShipSpawnData(prefab, Vector3.zero, rotation);

                    LevelGenerationContext context = new LevelGenerationContext(template, new ShipSpawnData[] { ship }, Array.Empty<LandingPadSpawnData>(), Array.Empty<ObstacleSpawnData>());

                    Vector3 center = _centerCalculator.Calculate(template, ship);
                    float radius = prefab.CollisionArea.Radius;

                    TestShape(context, center, radius, radius, firstCollider, secondCollider, $"{sourceTemplate.name} | {prefab.name} | Rotation: {angle}");
                }
            }

            foreach (LandingPad prefab in catalog.LandingPads)
            {
                LandingPadSpawnData landingPad = new LandingPadSpawnData(prefab, Vector3.zero);

                LevelGenerationContext context = new LevelGenerationContext(template, Array.Empty<ShipSpawnData>(), new LandingPadSpawnData[] { landingPad }, Array.Empty<ObstacleSpawnData>());

                if (_boxGeometryCalculator.TryCalculateLandingPadGeometry(template, landingPad, out BoxColliderGeometry geometry) == false)
                {
                    _failedTests++;
                    Debug.LogError($"Cannot calculate geometry: {prefab.name}");
                    continue;
                }

                TestBox(context, geometry, firstCollider, secondCollider, $"{sourceTemplate.name} | {prefab.name}");
            }

            foreach (Obstacle prefab in catalog.Obstacles)
            {
                foreach (float angle in _testAngles)
                {
                    Quaternion rotation = GetLocalRotation(template, prefab.transform, angle);

                    ObstacleSpawnData obstacle = new ObstacleSpawnData(prefab, Vector3.zero, rotation);

                    LevelGenerationContext context = new LevelGenerationContext(template, Array.Empty<ShipSpawnData>(), Array.Empty<LandingPadSpawnData>(), new ObstacleSpawnData[] { obstacle });

                    BoxColliderGeometry geometry = _boxGeometryCalculator.Calculate(template, prefab.Collider, prefab.transform, obstacle.Position, obstacle.Rotation);

                    TestBox(context, geometry, firstCollider, secondCollider, $"{sourceTemplate.name} | {prefab.name} | Rotation: {angle}");
                }
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(template.gameObject);
            UnityEngine.Object.DestroyImmediate(fixture);
        }
    }

    private void TestBox(LevelGenerationContext context, BoxColliderGeometry geometry, BoxCollider firstCollider, BoxCollider secondCollider, string description)
    {
        Vector3 right = geometry.Rotation * Vector3.right;
        Vector3 up = geometry.Rotation * Vector3.up;
        Vector3 forward = geometry.Rotation * Vector3.forward;

        float extentX = Mathf.Abs(right.x) * geometry.HalfSize.x + Mathf.Abs(up.x) * geometry.HalfSize.y + Mathf.Abs(forward.x) * geometry.HalfSize.z;

        float boundingRadius = geometry.HalfSize.magnitude;

        TestShape(context, geometry.Center, extentX, boundingRadius, firstCollider, secondCollider, description);
    }

    private void TestShape(LevelGenerationContext context, Vector3 center, float extentX, float boundingRadius, BoxCollider firstCollider, BoxCollider secondCollider, string description)
    {
        if (extentX <= 0f || boundingRadius <= 0f)
        {
            _failedTests++;
            Debug.LogError($"{description} | Invalid geometry");
            return;
        }

        float halfSize = boundingRadius * FixtureSizeMultiplier + FixturePadding;

        float minX = center.x - halfSize;
        float maxX = center.x + halfSize;
        float minZ = center.z - halfSize;
        float maxZ = center.z + halfSize;

        float partialEdge = center.x + extentX * PartialExtentMultiplier;

        // Test 1: object completely inside.
        SetRectangle(firstCollider, minX, maxX, minZ, maxZ);
        SetMapColliders(context.Template.MapBounds, firstCollider);

        Check(context, true, $"{description} | Completely inside");

        // Test 2: object partially outside.
        SetRectangle(firstCollider, minX, partialEdge, minZ, maxZ);

        Check(context, false, $"{description} | Partially outside");

        // Test 3: object partially inside a map cutout.
        float cutoutEdge = center.z + halfSize * PartialExtentMultiplier;

        SetRectangle(secondCollider, partialEdge, maxX, cutoutEdge, maxZ);
        SetMapColliders(context.Template.MapBounds, firstCollider, secondCollider);

        Check(context, false, $"{description} | Map cutout");
    }

    private void SetRectangle(BoxCollider collider, float minX, float maxX, float minZ, float maxZ)
    {
        collider.center = new Vector3((minX + maxX) * PartialExtentMultiplier, 0f, (minZ + maxZ) * PartialExtentMultiplier);
        collider.size = new Vector3(maxX - minX, FixtureHeight, maxZ - minZ);
    }

    private void SetMapColliders(MapBounds mapBounds, params BoxCollider[] colliders)
    {
        SerializedObject serializedObject = new SerializedObject(mapBounds);
        SerializedProperty property = serializedObject.FindProperty("_colliders");

        if (property == null)
            throw new InvalidOperationException("MapBounds._colliders field not found.");

        property.arraySize = colliders.Length;

        for (int i = 0; i < colliders.Length; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue = colliders[i];

        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private Quaternion GetLocalRotation(LevelTemplate template, Transform prefabTransform, float angle)
    {
        Quaternion worldRotation = Quaternion.AngleAxis(angle, Vector3.up) * prefabTransform.rotation;

        return Quaternion.Inverse(template.transform.rotation) * worldRotation;
    }

    private LevelGenerationContext CreateShipContext(LevelTemplate template, Ship prefab, Vector3 position)
    {
        Quaternion rotation = GetLocalRotation(template, prefab.transform, 0f);

        ShipSpawnData ship = new ShipSpawnData(prefab, position, rotation);

        return new LevelGenerationContext(template, new ShipSpawnData[] { ship }, Array.Empty<LandingPadSpawnData>(), Array.Empty<ObstacleSpawnData>());
    }

    private LevelGenerationContext CreateLandingPadContext(LevelTemplate template, LandingPad prefab, Vector3 position)
    {
        LandingPadSpawnData landingPad = new LandingPadSpawnData(prefab, position);

        return new LevelGenerationContext(template, Array.Empty<ShipSpawnData>(), new LandingPadSpawnData[] { landingPad }, Array.Empty<ObstacleSpawnData>());
    }

    private LevelGenerationContext CreateObstacleContext(LevelTemplate template, Obstacle prefab, Vector3 position)
    {
        Quaternion rotation = GetLocalRotation(template, prefab.transform, 0f);

        ObstacleSpawnData obstacle = new ObstacleSpawnData(prefab, position, rotation);

        return new LevelGenerationContext(template, Array.Empty<ShipSpawnData>(), Array.Empty<LandingPadSpawnData>(), new ObstacleSpawnData[] { obstacle });
    }

    private void Check(LevelGenerationContext context, bool expectedResult, string description)
    {
        bool actualResult = _constraint.Validate(context);

        if (actualResult == expectedResult)
        {
            _passedTests++;
            return;
        }

        _failedTests++;

        Debug.LogError($"{description}. Expected: {expectedResult}. Actual: {actualResult}.");
    }
}
