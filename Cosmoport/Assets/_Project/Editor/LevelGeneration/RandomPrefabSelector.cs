using System;
using System.Collections.Generic;

public class RandomPrefabSelector
{
    private const int FirstIndex = 0;
    private const int EmptyCount = 0;

    public T Select<T>(IReadOnlyList<T> availablePrefabs)
    {
        if (availablePrefabs == null || availablePrefabs.Count == EmptyCount)
            throw new InvalidOperationException("No prefabs available.");

        int randomIndex = UnityEngine.Random.Range(FirstIndex, availablePrefabs.Count);

        return availablePrefabs[randomIndex];
    }
}