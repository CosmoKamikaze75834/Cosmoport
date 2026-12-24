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

    public int? LandingPadPointCount => _landingPadPointsRoot == null ? (int?)null : _landingPadPointsRoot.childCount;
    public int? ShipSpawnPointCount => _shipSpawnPointsRoot == null ? (int?)null : _shipSpawnPointsRoot.childCount;
    public int? ObstaclePointCount => _obstaclePointsRoot == null ? (int?)null : _obstaclePointsRoot.childCount;

    public IReadOnlyList<Transform> LandingPadPoints => GetChildPoints(_landingPadPointsRoot);
    public IReadOnlyList<Transform> ShipSpawnPoints => GetChildPoints(_shipSpawnPointsRoot);
    public IReadOnlyList<Transform> ObstaclePoints => GetChildPoints(_obstaclePointsRoot);

    private IReadOnlyList<Transform> GetChildPoints(Transform parent)
    {
        Transform[] points = new Transform[parent.childCount];

        for (int i = 0; i < points.Length; i++)
            points[i] = parent.GetChild(i);

        return points;
    }
}