using System;

public class LevelGenerationAttempt
{
    public int Seed { get; }
    public int LevelNumber { get; }
    public int AttemptNumber { get; }
    public LevelTemplate Template { get; }
    public LevelGenerationContext Context { get; }
    public Exception Error { get; }
    public bool NoShipPosition => Context == null && Error == null;

    public LevelGenerationAttempt(int seed, int levelNumber, int attemptNumber,
        LevelTemplate template, LevelGenerationContext context = null, Exception error = null)
    {
        Seed = seed;
        LevelNumber = levelNumber;
        AttemptNumber = attemptNumber;
        Template = template;
        Context = context;
        Error = error;
    }
}