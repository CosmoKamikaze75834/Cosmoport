using System;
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

    public IReadOnlyList<Transform> LandingPadPoints => GetOrCachePoints(ref _landingPadPoints, template => template.LandingPadPoints);
    public IReadOnlyList<Transform> ShipSpawnPoints => GetOrCachePoints(ref _shipSpawnPoints, template => template.ShipSpawnPoints);
    public IReadOnlyList<Transform> ObstaclePoints => GetOrCachePoints(ref _obstaclePoints, template => template.ObstaclePoints);

    private IReadOnlyList<Transform> GetOrCachePoints(ref IReadOnlyList<Transform> cachedPoints, Func<LevelTemplate, IReadOnlyList<Transform>> getPoints)
    {
        if (cachedPoints == null)
            cachedPoints = getPoints(_template);

        return cachedPoints;
    }
}