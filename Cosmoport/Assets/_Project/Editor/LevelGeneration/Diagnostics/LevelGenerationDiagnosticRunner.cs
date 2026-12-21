using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class LevelGenerationDiagnosticRunner
{
    private const int MinAttemptCount = 0;
    private const int FirstAttemptNumber = 1;

    private readonly LevelPlacementGenerator _placementGenerator;
    private readonly Action<LevelGenerationAttempt> _processAttempt;

    public LevelGenerationDiagnosticRunner(LevelPlacementGenerator placementGenerator, Action<LevelGenerationAttempt> processAttempt)
    {
        _placementGenerator = placementGenerator;
        _processAttempt = processAttempt;
    }

    public void Run(IReadOnlyList<int> levelNumbers, int attemptsPerLevel, int seed)
    {
        ValidateArguments(levelNumbers, attemptsPerLevel);

        Random.State previousState = GenerateWithSeed(seed);

        try
        {
            foreach (int levelNumber in levelNumbers)
            {
                for (int i = 0; i < attemptsPerLevel; i++)
                {
                    LevelGenerationAttempt attempt = RunAttempt(levelNumber, i + FirstAttemptNumber, seed);

                    _processAttempt(attempt);
                }
            }
        }
        finally
        {
            RestoreRandomState(previousState);
        }
    }

    private void ValidateArguments(IReadOnlyList<int> levelNumbers, int attemptsPerLevel)
    {
        if (levelNumbers == null)
            throw new ArgumentNullException(nameof(levelNumbers));

        if (attemptsPerLevel <= MinAttemptCount)
            throw new ArgumentOutOfRangeException(nameof(attemptsPerLevel));
    }

    private Random.State GenerateWithSeed(int seed)
    {
        Random.State previousState = Random.state;

        Random.InitState(seed);

        return previousState;
    }

    private void RestoreRandomState(Random.State previousState)
    {
        Random.state = previousState;
    }

    private LevelGenerationAttempt RunAttempt(int levelNumber, int attemptNumber, int seed)
    {
        LevelTemplate template = null;

        try
        {
            LevelGenerationContext context = _placementGenerator.Generate(levelNumber, out template);

            return new LevelGenerationAttempt(seed, levelNumber, attemptNumber, template, context);
        }
        catch (Exception error)
        {
            return new LevelGenerationAttempt(seed, levelNumber, attemptNumber, template, error: error);
        }
    }
}