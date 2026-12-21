using System.Collections.Generic;

public class LevelGenerationContext
{
    public LevelTemplate Template { get; }
    public IReadOnlyList<ShipSpawnData> Ships { get; }
    public IReadOnlyList<LandingPadSpawnData> LandingPads { get; }
    public IReadOnlyList<ObstacleSpawnData> Obstacles { get; }

    public LevelGenerationContext(LevelTemplate template, IReadOnlyList<ShipSpawnData> ships, IReadOnlyList<LandingPadSpawnData> landingPads, 
        IReadOnlyList<ObstacleSpawnData> obstacles)
    {
        Template = template;
        Ships = ships;
        LandingPads = landingPads;
        Obstacles = obstacles;
    }
}