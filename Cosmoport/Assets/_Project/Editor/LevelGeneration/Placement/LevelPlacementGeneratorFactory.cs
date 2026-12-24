using System;
using System.Collections.Generic;

public class LevelPlacementGeneratorFactory
{
    public LevelPlacementGenerator Create(IReadOnlyList<LevelGenerationConfig> configs, LevelObjectCatalog catalog)
    {
        ValidateArguments(configs, catalog);

        LevelGenerationParametersSelector parametersSelector = new LevelGenerationParametersSelector(new LevelObjectCountCalculator());
        LevelGenerationPreparer preparer = new LevelGenerationPreparer(configs, parametersSelector);

        LevelTemplatePointCache pointCache = new LevelTemplatePointCache();
        RandomElementSelector prefabSelector = new RandomElementSelector();
        PlacementPointSelector pointSelector = new PlacementPointSelector(prefabSelector);
        SpawnTransformCalculator transformCalculator = new SpawnTransformCalculator(new SpawnRotationGenerator());

        LandingPadGenerator landingPadGenerator = new LandingPadGenerator(catalog, pointCache, pointSelector, prefabSelector, transformCalculator);
        ShipGenerator shipGenerator = new ShipGenerator(catalog, pointCache, pointSelector, prefabSelector, transformCalculator);
        ObstacleGenerator obstacleGenerator = new ObstacleGenerator(catalog, pointCache, pointSelector, prefabSelector, transformCalculator);

        return new LevelPlacementGenerator(preparer, pointCache, landingPadGenerator, shipGenerator, obstacleGenerator);
    }

    private void ValidateArguments(IReadOnlyList<LevelGenerationConfig> configs, LevelObjectCatalog catalog)
    {
        if (configs == null)
            throw new ArgumentNullException(nameof(configs));

        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog));
    }
}