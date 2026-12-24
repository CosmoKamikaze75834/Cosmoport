using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Level Generation/Level Data", fileName = "LevelData")]
public class LevelData : ScriptableObject
{
    [SerializeField] private int _levelNumber;
    [SerializeField] private LevelTemplate _template;

    [SerializeField] private List<ShipSpawnData> _ships;
    [SerializeField] private List<LandingPadSpawnData> _landingPads;
    [SerializeField] private List<ObstacleSpawnData> _obstacles;

    [SerializeField] private bool _hasTimeLimit;
    [SerializeField] private float _timeLimit;

    public int LevelNumber => _levelNumber;
    public LevelTemplate Template => _template;

    public IReadOnlyList<ShipSpawnData> Ships => _ships;
    public IReadOnlyList<LandingPadSpawnData> LandingPads => _landingPads;
    public IReadOnlyList<ObstacleSpawnData> Obstacles => _obstacles;

    public bool HasTimeLimit => _hasTimeLimit;
    public float TimeLimit => _timeLimit;

    public void Initialize(int levelNumber, LevelTemplate template, IReadOnlyList<ShipSpawnData> ships, 
        IReadOnlyList<LandingPadSpawnData> landingPads, IReadOnlyList<ObstacleSpawnData> obstacles, bool hasTimeLimit, float timeLimit)
    {
        _levelNumber = levelNumber;
        _template = template;

        _ships = new List<ShipSpawnData>(ships);
        _landingPads = new List<LandingPadSpawnData>(landingPads);
        _obstacles = new List<ObstacleSpawnData>(obstacles);

        _hasTimeLimit = hasTimeLimit;
        _timeLimit = timeLimit;
    }
}