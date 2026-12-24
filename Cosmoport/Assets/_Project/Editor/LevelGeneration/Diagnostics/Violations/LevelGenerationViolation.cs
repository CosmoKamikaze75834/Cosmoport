public abstract class LevelGenerationViolation
{
    public LevelGenerationViolationType Type { get; }

    protected LevelGenerationViolation(LevelGenerationViolationType type)
    {
        Type = type;
    }
}