using System.Collections.Generic;
using UnityEngine;

public class LevelBoundsViolation : LevelGenerationViolation
{
    public ISpawnData<MonoBehaviour> SpawnData { get; }
    public IReadOnlyList<Vector3> OutsidePoints { get; }

    public LevelBoundsViolation(ISpawnData<MonoBehaviour> spawnData, IReadOnlyList<Vector3> outsidePoints) : base(LevelGenerationViolationType.LevelBounds)
    {
        SpawnData = spawnData;
        OutsidePoints = new List<Vector3>(outsidePoints).AsReadOnly();
    }
}