using System;
using UnityEngine;

[Serializable]
public struct LandingPadSpawnData : ISpawnData<LandingPad>
{
    [SerializeField] private LandingPad _prefab;
    [SerializeField] private Vector3 _position;
    [SerializeField] private Quaternion _rotation;

    public LandingPad Prefab => _prefab;
    public Vector3 Position => _position;
    public Quaternion Rotation => _rotation;

    public LandingPadSpawnData(LandingPad prefab, Vector3 position, Quaternion rotation)
    {
        _prefab = prefab;
        _position = position;
        _rotation = rotation;
    }
}