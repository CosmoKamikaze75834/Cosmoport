using System;
using System.Collections.Generic;

public class LevelGenerationDiagnosticRunnerFactory
{
    public LevelGenerationDiagnosticRunner Create(IReadOnlyList<LevelGenerationConfig> configs, LevelObjectCatalog catalog, Action<LevelGenerationAttempt> processAttempt)
    {
        LevelPlacementGeneratorFactory factory = new LevelPlacementGeneratorFactory();
        LevelPlacementGenerator placementGenerator = factory.Create(configs, catalog);

        LevelGenerationParametersSelector parametersSelector = new LevelGenerationParametersSelector(new LevelObjectCountCalculator());
        LevelGenerationConfigValidator configValidator = new LevelGenerationConfigValidator(new LevelNumberValidator(), new LevelTemplatePointsValidator(parametersSelector));

        return new LevelGenerationDiagnosticRunner(placementGenerator, configs, configValidator, processAttempt);
    }
}