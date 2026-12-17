using System;
using System.Collections.Generic;

public class ObjectPairChecker
{
    private const int FirstIndex = 0;
    private const int NextIndexOffset = 1;

    public bool HasMatchingPair<T>(IReadOnlyList<T> objects, Func<T, T, bool> predicate)
    {
        for (int i = FirstIndex; i < objects.Count; i++)
        {
            for (int j = i + NextIndexOffset; j < objects.Count; j++)
            {
                if (predicate(objects[i], objects[j]))
                    return true;
            }
        }

        return false;
    }

    public bool HasMatchingPair<TFirst, TSecond>(IReadOnlyList<TFirst> firstObjects, IReadOnlyList<TSecond> secondObjects, Func<TFirst, TSecond, bool> predicate)
    {
        foreach (TFirst first in firstObjects)
        {
            foreach (TSecond second in secondObjects)
            {
                if (predicate(first, second))
                    return true;
            }
        }

        return false;
    }
}