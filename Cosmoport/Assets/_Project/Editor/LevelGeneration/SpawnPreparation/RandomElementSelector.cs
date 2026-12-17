using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class RandomElementSelector
{
    private const int FirstIndex = 0;
    private const int EmptyCount = 0;

    public T Select<T>(IReadOnlyList<T> availablePrefabs)
    {
        if (availablePrefabs == null)
            throw new ArgumentNullException(nameof(availablePrefabs));

        if (availablePrefabs.Count == EmptyCount)
            throw new InvalidOperationException("No prefabs available.");

        int randomIndex = Random.Range(FirstIndex, availablePrefabs.Count);

        return availablePrefabs[randomIndex];
    }
}