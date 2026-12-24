using System;
using System.Collections.Generic;

public class LevelPlacementGenerator
{
    private readonly LevelGenerationPreparer _preparer;
    private readonly LevelTemplatePointCache _pointCache;
    private readonly LandingPadGenerator _landingPadGenerator;
    private readonly ShipGenerator _shipGenerator;
    private readonly ObstacleGenerator _obstacleGenerator;

    public LevelPlacementGenerator(LevelGenerationPreparer preparer, LevelTemplatePointCache pointCache, LandingPadGenerator landingPadGenerator, ShipGenerator shipGenerator, ObstacleGenerator obstacleGenerator)
    {
        _preparer = preparer;
        _pointCache = pointCache;
        _landingPadGenerator = landingPadGenerator;
        _shipGenerator = shipGenerator;
        _obstacleGenerator = obstacleGenerator;
    }

    public LevelGenerationContext Generate(int levelNumber, out LevelTemplate template)
    {
        LevelGenerationPreparationResult preparation = PrepareLevel(levelNumber);
        template = preparation.Template;

        List<LandingPadSpawnData> landingPads = _landingPadGenerator.Generate(preparation);
        List<ShipSpawnData> ships = _shipGenerator.Generate(template, landingPads);

        if (ships == null)
            return null;

        List<ObstacleSpawnData> obstacles = _obstacleGenerator.Generate(template, preparation.Parameters.ObstacleCount);

        return new LevelGenerationContext(preparation, ships, landingPads, obstacles);
    }

    public void ClearPointCache()
    {
        _pointCache.Clear();
    }

    private LevelGenerationPreparationResult PrepareLevel(int levelNumber)
    {
        LevelGenerationPreparationResult preparation = _preparer.Prepare(levelNumber);

        if (preparation == null)
            throw new InvalidOperationException($"No generation config for level {levelNumber}.");

        if (preparation.Template == null)
            throw new InvalidOperationException($"No template for level {levelNumber}.");

        return preparation;
    }
}