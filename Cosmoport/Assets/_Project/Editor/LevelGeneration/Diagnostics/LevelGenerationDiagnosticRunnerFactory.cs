using System;
using System.Collections.Generic;

public class LevelGenerationDiagnosticRunnerFactory
{
    public LevelGenerationDiagnosticRunner Create(IReadOnlyList<LevelGenerationConfig> configs, LevelObjectCatalog catalog, Action<LevelGenerationAttempt> processAttempt)
    {
        LevelPlacementGeneratorFactory factory = new LevelPlacementGeneratorFactory();
        LevelPlacementGenerator placementGenerator = factory.Create(configs, catalog);

        return new LevelGenerationDiagnosticRunner(placementGenerator, processAttempt);
    }
}