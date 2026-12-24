using System.Collections.Generic;

public class LevelNumberValidator
{
    private const int MinLevelNumber = 1;

    public void ValidateConfiguredNumbers(IReadOnlyList<int> numbers, string source, Dictionary<int, string> firstOccurrences, List<string> errors)
    {
        if (numbers == null || numbers.Count == 0)
        {
            errors.Add($"{source} — не указаны номера уровней.");
            return;
        }

        for (int i = 0; i < numbers.Count; i++)
        {
            int number = numbers[i];
            string location = $"{source}, LevelNumbers[{i}]";

            if (number < MinLevelNumber)
                errors.Add($"{location} — номер уровня {number} должен быть не меньше {MinLevelNumber}.");

            if (firstOccurrences.TryGetValue(number, out string firstLocation))
                errors.Add($"{location} — уровень {number} уже указан в {firstLocation}.");
            else
                firstOccurrences.Add(number, location);
        }
    }

    public void ValidateRequestedNumbers(HashSet<int> requested, IReadOnlyDictionary<int, string> firstOccurrences, List<string> errors)
    {
        if (requested == null)
            return;

        if (requested.Count == 0)
            errors.Add("Не выбраны уровни для генерации.");

        foreach (int number in requested)
        {
            if (!firstOccurrences.ContainsKey(number))
                errors.Add($"Для запрошенного уровня {number} нет конфигурации.");
        }
    }
}
