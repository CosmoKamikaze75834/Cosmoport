public class LevelGenerationPreparationResult
{
    public int LevelNumber { get; }
    public LevelTemplate Template { get; }
    public LevelGenerationParameters Parameters { get; }

    public LevelGenerationPreparationResult(int levelNumber, LevelTemplate template, LevelGenerationParameters parameters)
    {
        LevelNumber = levelNumber;
        Template = template;
        Parameters = parameters;
    }
}