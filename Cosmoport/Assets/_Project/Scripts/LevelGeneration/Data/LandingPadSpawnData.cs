using System;
using UnityEngine;

[Serializable]
public struct LandingPadSpawnData
{
    [SerializeField] private LandingPad _prefab;
    [SerializeField] private Vector3 _position;

    public Vector3 Position => _position;
    public LandingPad Prefab => _prefab;

    public LandingPadSpawnData(LandingPad prefab, Vector3 position)
    {
        _position = position;
        _prefab = prefab;
    }
}