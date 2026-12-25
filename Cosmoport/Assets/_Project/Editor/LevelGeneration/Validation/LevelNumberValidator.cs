using System.Collections.Generic;

public class LevelNumberValidator
{
    private const int MinLevelNumber = 1;
    private const int EmptyLevelCount = 0;

    public void ValidateConfiguredNumbers(IReadOnlyList<int> levelNumbers, string configSource, Dictionary<int, string> firstOccurrences, List<string> errors)
    {
        if (levelNumbers == null || levelNumbers.Count == EmptyLevelCount)
        {
            errors.Add($"{configSource} — не указаны номера уровней.");
            return;
        }

        for (int i = 0; i < levelNumbers.Count; i++)
        {
            int number = levelNumbers[i];
            string location = $"{configSource}, LevelNumbers[{i}]";

            if (number < MinLevelNumber)
                errors.Add($"{location} — номер уровня {number} должен быть не меньше {MinLevelNumber}.");

            if (firstOccurrences.TryGetValue(number, out string firstLocation))
                errors.Add($"{location} — уровень {number} уже указан в {firstLocation}.");
            else
                firstOccurrences.Add(number, location);
        }
    }

    public HashSet<int> CollectRequestedNumbers(IReadOnlyList<int> levelNumbers, List<string> errors)
    {
        if (levelNumbers == null)
            return null;

        HashSet<int> requestedLevelNumbers = new HashSet<int>();

        foreach (int number in levelNumbers)
        {
            if (requestedLevelNumbers.Add(number) == false)
                errors.Add($"Уровень {number} повторно указан в списке запрошенных уровней.");
        }

        return requestedLevelNumbers;
    }

    public void ValidateRequestedNumbers(HashSet<int> requestedLevelNumbers, IReadOnlyDictionary<int, string> firstOccurrences, List<string> errors)
    {
        if (requestedLevelNumbers == null)
            return;

        if (requestedLevelNumbers.Count == EmptyLevelCount)
            errors.Add("Не выбраны уровни для генерации.");

        foreach (int number in requestedLevelNumbers)
        {
            if (firstOccurrences.ContainsKey(number) == false)
                errors.Add($"Для запрошенного уровня {number} нет конфигурации.");
        }
    }
}