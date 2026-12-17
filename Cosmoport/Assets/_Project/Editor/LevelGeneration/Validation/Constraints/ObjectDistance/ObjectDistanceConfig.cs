using UnityEngine;

[CreateAssetMenu(fileName = "ObjectDistanceConfig", menuName = "Cosmoport/Level Generation/Object Distance Config")]
public class ObjectDistanceConfig : ScriptableObject
{
    [SerializeField, Min(0f)] private float _minShipObstacleDistance;
    [SerializeField, Min(0f)] private float _minLandingPadObstacleDistance;

    public float MinShipObstacleDistance => _minShipObstacleDistance;
    public float MinLandingPadObstacleDistance => _minLandingPadObstacleDistance;
}