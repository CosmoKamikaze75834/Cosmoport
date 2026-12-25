using System.Collections.Generic;
using UnityEngine;

public class LevelGenerationConfigValidator
{
    private const int EmptyConfigCount = 0;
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

        if (configs == null || configs.Count == EmptyConfigCount)
        {
            errors.Add("Не заданы конфигурации генерации.");
            return errors;
        }

        HashSet<int> requestedLevelNumbers = _numberValidator.CollectRequestedNumbers(levelNumbers, errors);
        Dictionary<int, string> firstOccurrences = new Dictionary<int, string>();

        for (int i = 0; i < configs.Count; i++)
            ValidateConfig(configs[i], i, requestedLevelNumbers, firstOccurrences, errors);

        _numberValidator.ValidateRequestedNumbers(requestedLevelNumbers, firstOccurrences, errors);
        return errors;
    }

    private void ValidateConfig(LevelGenerationConfig config, int configIndex, HashSet<int> requestedLevelNumbers, Dictionary<int, string> firstOccurrences, List<string> errors)
    {
        if (config == null)
        {
            errors.Add($"Конфигурация [{configIndex}] не назначена.");
            return;
        }

        string configSource = $"[{configIndex}] {config.name}";

        if (config.Template == null)
            errors.Add($"{configSource} — не назначен шаблон уровня.");

        _numberValidator.ValidateConfiguredNumbers(config.LevelNumbers, configSource, firstOccurrences, errors);
        bool validShips = ValidateRange(config.ShipCountRange, MinShipCount, "ShipCountRange", configSource, errors);
        bool validObstacles = ValidateRange(config.ObstacleCountRange, MinObstacleCount, "ObstacleCountRange", configSource, errors);

        if (validShips && validObstacles)
            _pointsValidator.Validate(config, configSource, requestedLevelNumbers, errors);

        ValidateTimeLimit(config, configSource, errors);
    }

    private bool ValidateRange(Vector2Int range, int minimum, string field, string configSource, List<string> errors)
    {
        if (range.x >= minimum && range.x <= range.y)
            return true;

        errors.Add($"{configSource} — {field} ({range.x}, {range.y}) должен удовлетворять условию {minimum} ≤ X ≤ Y.");
        return false;
    }

    private void ValidateTimeLimit(LevelGenerationConfig config, string configSource, List<string> errors)
    {
        if (config.HasTimeLimit == false)
            return;

        if (config.TimeLimit <= MinTimeLimit || float.IsNaN(config.TimeLimit) || float.IsInfinity(config.TimeLimit))
            errors.Add($"{configSource} — при включённом таймере TimeLimit должен быть конечным числом больше нуля.");
    }
}