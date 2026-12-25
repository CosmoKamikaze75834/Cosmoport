using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelTemplate : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _map;
    [SerializeField] private MapBounds _mapBounds;

    [SerializeField] private Transform _landingPadPointsRoot;
    [SerializeField] private Transform _shipSpawnPointsRoot;
    [SerializeField] private Transform _obstaclePointsRoot;

    public MapBounds MapBounds => _mapBounds;
    public SpriteRenderer Map => _map;

    public int? LandingPadPointCount => GetChildPointCount(_landingPadPointsRoot);
    public int? ShipSpawnPointCount => GetChildPointCount(_shipSpawnPointsRoot);
    public int? ObstaclePointCount => GetChildPointCount(_obstaclePointsRoot);

    public IReadOnlyList<Transform> LandingPadPoints => GetChildPoints(_landingPadPointsRoot);
    public IReadOnlyList<Transform> ShipSpawnPoints => GetChildPoints(_shipSpawnPointsRoot);
    public IReadOnlyList<Transform> ObstaclePoints => GetChildPoints(_obstaclePointsRoot);

    private IReadOnlyList<Transform> GetChildPoints(Transform parent)
    {
        if (parent == null)
            throw new InvalidOperationException("Parent transform is not assigned");

        Transform[] points = new Transform[parent.childCount];

        for (int i = 0; i < points.Length; i++)
            points[i] = parent.GetChild(i);

        return points;
    }

    private int? GetChildPointCount(Transform parent)
    {
        if(parent == null) 
            return null;

        return parent.childCount;
    }
}