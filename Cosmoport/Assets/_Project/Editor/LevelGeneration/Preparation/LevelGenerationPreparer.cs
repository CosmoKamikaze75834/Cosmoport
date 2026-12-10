using System.Collections.Generic;

public class LevelGenerationPreparer
{
    private readonly IReadOnlyList<LevelGenerationConfig> _configs;
    private readonly LevelGenerationParametersSelector _parametersSelector;

    public LevelGenerationPreparer(IReadOnlyList<LevelGenerationConfig> configs, LevelGenerationParametersSelector parametersSelector)
    {
        _configs = configs;
        _parametersSelector = parametersSelector;
    }

    public LevelGenerationPreparationResult Prepare(int levelNumber)
    {
        LevelGenerationConfig config = FindConfig(levelNumber);

        if (config == null)
            return null;

        LevelTemplate template = config.Template;
        LevelGenerationParameters parameters = _parametersSelector.Select(config, levelNumber);

        return new LevelGenerationPreparationResult(levelNumber, template, parameters);
    }

    private LevelGenerationConfig FindConfig(int levelNumber)
    {
        foreach (LevelGenerationConfig config in _configs)
        {
            foreach (int number in config.LevelNumbers)
            {
                if (number == levelNumber)
                    return config;
            }
        }

        return null;
    }
}