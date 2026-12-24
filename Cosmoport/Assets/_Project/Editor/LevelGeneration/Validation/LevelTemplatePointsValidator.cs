using System.Collections.Generic;
using UnityEngine;

public class LevelTemplatePointsValidator
{
    private readonly LevelGenerationParametersSelector _parametersSelector;

    public LevelTemplatePointsValidator(LevelGenerationParametersSelector parametersSelector)
    {
        _parametersSelector = parametersSelector;
    }

    public void Validate(LevelGenerationConfig config, string source, HashSet<int> requested, List<string> errors)
    {
        if (config.Template == null || config.LevelNumbers == null)
            return;

        int maxShips = 0;
        int maxObstacles = 0;
        bool selected = false;

        for (int i = 0; i < config.LevelNumbers.Count; i++)
        {
            if (requested != null && !requested.Contains(config.LevelNumbers[i]))
                continue;

            selected = true;
            maxShips = Mathf.Max(maxShips, _parametersSelector.GetMaximumCount(config, i, config.ShipCountRange));
            maxObstacles = Mathf.Max(maxObstacles, _parametersSelector.GetMaximumCount(config, i, config.ObstacleCountRange));
        }

        if (!selected)
            return;

        ValidatePoints(config.Template.LandingPadPointCount, maxShips, "площадок", source, errors);
        ValidatePoints(config.Template.ShipSpawnPointCount, maxShips, "кораблей", source, errors);

        if (maxObstacles > 0)
            ValidatePoints(config.Template.ObstaclePointCount, maxObstacles, "препятствий", source, errors);
    }

    private void ValidatePoints(int? available, int required, string group, string source, List<string> errors)
    {
        if (!available.HasValue)
            errors.Add($"{source} — не назначен корень точек для {group}.");
        else if (available.Value < required)
            errors.Add($"{source} — недостаточно точек для {group}. Доступно {available.Value}, может потребоваться {required}.");
    }
}
