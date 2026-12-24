using System.Collections.Generic;

public class LevelGenerationPreparer
{
    private const int LevelNotFoundIndex = -1;

    private readonly IReadOnlyList<LevelGenerationConfig> _configs;
    private readonly LevelGenerationParametersSelector _parametersSelector;

    public LevelGenerationPreparer(IReadOnlyList<LevelGenerationConfig> configs, LevelGenerationParametersSelector parametersSelector)
    {
        _configs = configs;
        _parametersSelector = parametersSelector;
    }

    public LevelGenerationPreparationResult Prepare(int levelNumber)
    {
        LevelGenerationConfig config = FindConfig(levelNumber, out int levelIndex);

        if (config == null)
            return null;

        LevelTemplate template = config.Template;
        LevelGenerationParameters parameters = _parametersSelector.SelectByIndex(config, levelIndex);

        return new LevelGenerationPreparationResult(levelNumber, template, parameters);
    }

    private LevelGenerationConfig FindConfig(int levelNumber, out int levelIndex)
    {
        foreach (LevelGenerationConfig config in _configs)
        {
            for (int i = 0; i < config.LevelNumbers.Count; i++)
            {
                if (config.LevelNumbers[i] != levelNumber)
                    continue;

                levelIndex = i;
                return config;
            }
        }

        levelIndex = LevelNotFoundIndex;
        return null;
    }
}
