using System;
using UnityEngine;

public class LevelDataFactory
{
    public LevelData Create(LevelGenerationContext context)
    {
        if (context == null)
            throw new ArgumentNullException(nameof(context));

        LevelGenerationPreparationResult preparation = context.Preparation;
        LevelGenerationParameters parameters = preparation.Parameters;
        LevelData level = ScriptableObject.CreateInstance<LevelData>();

        try
        {
            level.Initialize(preparation.LevelNumber, context.Template, context.Ships, context.LandingPads, context.Obstacles, parameters.HasTimeLimit, parameters.TimeLimit);
            return level;
        }
        catch
        {
            UnityEngine.Object.DestroyImmediate(level);
            throw;
        }
    }
}