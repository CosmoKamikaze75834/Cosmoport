using System;
using UnityEngine;

[Serializable]
public struct ObstacleSpawnData : ISpawnData<Obstacle>
{
    [SerializeField] private Obstacle _prefab;
    [SerializeField] private Vector3 _position;
    [SerializeField] private Quaternion _rotation;

    public Obstacle Prefab => _prefab;
    public Vector3 Position => _position;
    public Quaternion Rotation => _rotation;

    public ObstacleSpawnData(Obstacle prefab, Vector3 position, Quaternion rotation)
    {
        _prefab = prefab;
        _position = position;
        _rotation = rotation;
    }
}