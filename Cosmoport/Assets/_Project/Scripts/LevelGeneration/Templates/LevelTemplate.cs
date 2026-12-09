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

    public IReadOnlyList<Transform> LandingPadPoints => GetChildPoints(_landingPadPointsRoot);
    public IReadOnlyList<Transform> ShipSpawnPoints => GetChildPoints(_shipSpawnPointsRoot);
    public IReadOnlyList<Transform> ObstaclePoints => GetChildPoints(_obstaclePointsRoot);

    private List<Transform> GetChildPoints(Transform parent)
    {
        List<Transform> points = new List<Transform>();

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            points.Add(child);
        }

        return points;
    }
}