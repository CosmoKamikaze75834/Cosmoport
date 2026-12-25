using System.Collections.Generic;
using UnityEngine;

public class LevelGenerationConfigValidator
{
    private const int MinShipCount = 1;
    private const int MinObstacleCount = 0;
    private const float MinTimeLimit = 0f;

    private readonly LevelNumberValidator _numberValidator;
    private readonly LevelTemplatePointsValidator _pointsValidator;

    public LevelGenerationConfigValidator(LevelNumberValidator numberValidator, LevelTemplatePointsValidator pointsValidator)
    {
        _numberValidator = numberValidator;
        _pointsValidator = pointsValidator;
    }

    public IReadOnlyList<string> Validate(IReadOnlyList<LevelGenerationConfig> configs, IReadOnlyList<int> levelNumbers = null)
    {
        List<string> errors = new List<string>();

        if (configs == null || configs.Count == 0)
        {
            errors.Add("Не заданы конфигурации генерации.");
            return errors;
        }

        HashSet<int> requested = _numberValidator.CollectRequestedNumbers(levelNumbers, errors);
        Dictionary<int, string> firstOccurrences = new Dictionary<int, string>();

        for (int i = 0; i < configs.Count; i++)
        {
            LevelGenerationConfig config = configs[i];

            if (config == null)
            {
                errors.Add($"Конфигурация [{i}] не назначена.");
                continue;
            }

            string source = $"[{i}] {config.name}";

            if (config.Template == null)
                errors.Add($"{source} — не назначен шаблон уровня.");

            _numberValidator.ValidateConfiguredNumbers(config.LevelNumbers, source, firstOccurrences, errors);
            bool validShips = ValidateRange(config.ShipCountRange, MinShipCount, "ShipCountRange", source, errors);
            bool validObstacles = ValidateRange(config.ObstacleCountRange, MinObstacleCount, "ObstacleCountRange", source, errors);

            if (validShips && validObstacles)
                _pointsValidator.Validate(config, source, requested, errors);

            if (config.HasTimeLimit && (config.TimeLimit <= MinTimeLimit || float.IsNaN(config.TimeLimit) || float.IsInfinity(config.TimeLimit)))
                errors.Add($"{source} — при включённом таймере TimeLimit должен быть конечным числом больше нуля.");
        }

        _numberValidator.ValidateRequestedNumbers(requested, firstOccurrences, errors);
        return errors;
    }

    private bool ValidateRange(Vector2Int range, int minimum, string field, string source, List<string> errors)
    {
        if (range.x >= minimum && range.x <= range.y)
            return true;

        errors.Add($"{source} — {field} ({range.x}, {range.y}) должен удовлетворять условию {minimum} ≤ X ≤ Y.");
        return false;
    }
}
