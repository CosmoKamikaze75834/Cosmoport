using System.Collections.Generic;
using UnityEngine;

public class LevelTemplatePoints
{
    private readonly LevelTemplate _template;

    private IReadOnlyList<Transform> _landingPadPoints;
    private IReadOnlyList<Transform> _shipSpawnPoints;
    private IReadOnlyList<Transform> _obstaclePoints;

    public LevelTemplatePoints(LevelTemplate template)
    {
        _template = template;
    }

    public IReadOnlyList<Transform> LandingPadPoints => _landingPadPoints ??= _template.LandingPadPoints;
    public IReadOnlyList<Transform> ShipSpawnPoints => _shipSpawnPoints ??= _template.ShipSpawnPoints;
    public IReadOnlyList<Transform> ObstaclePoints => _obstaclePoints ??= _template.ObstaclePoints;
}