using System;
using UnityEngine;

[Serializable]
public struct ShipSpawnData : ISpawnData<Ship>
{
    [SerializeField] private Ship _prefab;
    [SerializeField] private Vector3 _position;
    [SerializeField] private Quaternion _rotation;

    public Ship Prefab => _prefab;
    public Vector3 Position => _position;
    public Quaternion Rotation => _rotation;

    public ShipSpawnData(Ship prefab, Vector3 position, Quaternion rotation)
    {
        _prefab = prefab;
        _position = position;
        _rotation = rotation;
    }
}