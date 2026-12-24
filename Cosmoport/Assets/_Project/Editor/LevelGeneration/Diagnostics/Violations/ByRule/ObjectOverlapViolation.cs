using System.Collections.Generic;
using UnityEngine;

public class ObjectOverlapViolation : LevelGenerationViolation
{
    public ISpawnData<MonoBehaviour> FirstObject { get; }
    public ISpawnData<MonoBehaviour> SecondObject { get; }
    public IReadOnlyList<Vector3> IntersectionPoints { get; }//точки пересечения контуров
    public float PenetrationDepth { get; }//глубина проникновения

    // Направление смещения первого объекта при неподвижном втором.
    public Vector3 SeparationDirection { get; }

    public ObjectOverlapViolation(ISpawnData<MonoBehaviour> firstObject, ISpawnData<MonoBehaviour> secondObject, IReadOnlyList<Vector3> intersectionPoints,
        float penetrationDepth, Vector3 separationDirection) : base(LevelGenerationViolationType.ObjectOverlap)
    {
        FirstObject = firstObject;
        SecondObject = secondObject;
        IntersectionPoints = new List<Vector3>(intersectionPoints).AsReadOnly();
        PenetrationDepth = penetrationDepth;
        SeparationDirection = separationDirection;
    }
}