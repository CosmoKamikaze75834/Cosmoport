using System.Collections.Generic;
using UnityEngine;

public class BoxBoundsValidator
{
    private const int MinSampleCoordinate = -1;
    private const int MaxSampleCoordinate = 1;

    private readonly BoxColliderGeometryCalculator _boxGeometryCalculator;

    public BoxBoundsValidator(BoxColliderGeometryCalculator boxGeometryCalculator)
    {
        _boxGeometryCalculator = boxGeometryCalculator;
    }

    public bool Validate(LevelTemplate template, BoxCollider collider, Transform prefabTransform, Vector3 position, Quaternion rotation)
    {
        BoxColliderGeometry geometry = _boxGeometryCalculator.Calculate(template, collider, prefabTransform, position, rotation);

        return Validate(template.MapBounds, geometry);
    }

    public bool Validate(MapBounds mapBounds, BoxColliderGeometry geometry)
    {
        foreach (Vector3 worldPoint in GetWorldPoints(geometry))
        {
            if (mapBounds.Contains(worldPoint) == false)
                return false;
        }

        return true;
    }

    private IEnumerable<Vector3> GetWorldPoints(BoxColliderGeometry geometry)
    {
        for (int x = MinSampleCoordinate; x <= MaxSampleCoordinate; x++)
        {
            for (int y = MinSampleCoordinate; y <= MaxSampleCoordinate; y++)
            {
                for (int z = MinSampleCoordinate; z <= MaxSampleCoordinate; z++)
                {
                    Vector3 pointOffset = Vector3.Scale(geometry.HalfSize, new Vector3(x, y, z));
                    Vector3 worldPoint = geometry.Center + geometry.Rotation * pointOffset;

                    yield return worldPoint;
                }
            }
        }
    }
}