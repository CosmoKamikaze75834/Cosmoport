using System.Collections.Generic;
using UnityEngine;

public class LevelTemplatePointsValidator
{
    private const int NoObjects = 0;
    private const int FirstLevelIndex = 0;

    private readonly LevelGenerationParametersSelector _parametersSelector;

    public LevelTemplatePointsValidator(LevelGenerationParametersSelector parametersSelector)
    {
        _parametersSelector = parametersSelector;
    }

    public void Validate(LevelGenerationConfig config, string source, HashSet<int> requested, List<string> errors)
    {
        if (config.Template == null || config.LevelNumbers == null)
            return;

        if (TryGetMaximumCounts(config, requested, out int maxShips, out int maxObstacles) == false)
            return;

        ValidatePoints(config.Template.LandingPadPointCount, maxShips, "площадок", source, errors);
        ValidatePoints(config.Template.ShipSpawnPointCount, maxShips, "кораблей", source, errors);

        if (maxObstacles > NoObjects)
            ValidatePoints(config.Template.ObstaclePointCount, maxObstacles, "препятствий", source, errors);
    }

    private bool TryGetMaximumCounts(LevelGenerationConfig config, HashSet<int> requestedLevelNumbers, out int maxShips, out int maxObstacles)
    {
        maxShips = NoObjects;
        maxObstacles = NoObjects;
        bool hasSelectedLevels = false;

        for (int i = FirstLevelIndex; i < config.LevelNumbers.Count; i++)
        {
            if (requestedLevelNumbers != null && requestedLevelNumbers.Contains(config.LevelNumbers[i]) == false)
                continue;

            hasSelectedLevels = true;
            maxShips = Mathf.Max(maxShips, _parametersSelector.GetMaximumCount(config, i, config.ShipCountRange));
            maxObstacles = Mathf.Max(maxObstacles, _parametersSelector.GetMaximumCount(config, i, config.ObstacleCountRange));
        }

        return hasSelectedLevels;
    }

    private void ValidatePoints(int? available, int required, string group, string source, List<string> errors)
    {
        if (available.HasValue == false)
            errors.Add($"{source} — не назначен корень точек для {group}.");
        else if (available.Value < required)
            errors.Add($"{source} — недостаточно точек для {group}. Доступно {available.Value}, может потребоваться {required}.");
    }
}