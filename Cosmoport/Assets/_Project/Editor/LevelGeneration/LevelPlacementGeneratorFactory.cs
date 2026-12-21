using System;
using System.Collections.Generic;

public class LevelPlacementGeneratorFactory
{
    public LevelPlacementGenerator Create(IReadOnlyList<LevelGenerationConfig> configs, LevelObjectCatalog catalog)
    {
        ValidateArguments(configs, catalog);

        LevelGenerationParametersSelector parametersSelector = new LevelGenerationParametersSelector(new LevelObjectCountCalculator());
        LevelGenerationPreparer preparer = new LevelGenerationPreparer(configs, parametersSelector);

        RandomElementSelector prefabSelector = new RandomElementSelector();
        PlacementPointSelector pointSelector = new PlacementPointSelector(prefabSelector);
        SpawnRotationGenerator rotationGenerator = new SpawnRotationGenerator();

        LandingPadGenerator landingPadGenerator = new LandingPadGenerator(catalog, pointSelector, prefabSelector);
        ShipGenerator shipGenerator = new ShipGenerator(catalog, pointSelector, prefabSelector, rotationGenerator);
        ObstacleGenerator obstacleGenerator = new ObstacleGenerator(catalog, pointSelector, prefabSelector, rotationGenerator);

        return new LevelPlacementGenerator(preparer, landingPadGenerator, shipGenerator, obstacleGenerator);
    }

    private void ValidateArguments(IReadOnlyList<LevelGenerationConfig> configs, LevelObjectCatalog catalog)
    {
        if (configs == null)
            throw new ArgumentNullException(nameof(configs));

        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog));
    }
}