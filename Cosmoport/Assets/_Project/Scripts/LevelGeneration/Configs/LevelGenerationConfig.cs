using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Level Generation/Config")]
public class LevelGenerationConfig : ScriptableObject
{
    [SerializeField] private List<LevelTemplate> _availableTemplates;
    [SerializeField] private Vector2Int _shipCountRange;
    [SerializeField] private Vector2Int _obstacleCountRange;
    [SerializeField] private bool _hasTimeLimit;
    [SerializeField] private float _timeLimit;

    public IReadOnlyList<LevelTemplate> AvailableTemplates => _availableTemplates;
    public Vector2Int ShipCountRange => _shipCountRange;
    public Vector2Int ObstacleCountRange => _obstacleCountRange;
    public bool HasTimeLimit => _hasTimeLimit;
    public float TimeLimit => _timeLimit;
}