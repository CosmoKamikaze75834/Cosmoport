using System.Collections.Generic;

public class LevelGenerationContext
{
    public LevelGenerationPreparationResult Preparation { get; }
    public LevelTemplate Template => Preparation.Template;
    public IReadOnlyList<ShipSpawnData> Ships { get; }
    public IReadOnlyList<LandingPadSpawnData> LandingPads { get; }
    public IReadOnlyList<ObstacleSpawnData> Obstacles { get; }

    public LevelGenerationContext(LevelGenerationPreparationResult preparation, IReadOnlyList<ShipSpawnData> ships, IReadOnlyList<LandingPadSpawnData> landingPads, IReadOnlyList<ObstacleSpawnData> obstacles)
    {
        Preparation = preparation;
        Ships = ships;
        LandingPads = landingPads;
        Obstacles = obstacles;
    }
}