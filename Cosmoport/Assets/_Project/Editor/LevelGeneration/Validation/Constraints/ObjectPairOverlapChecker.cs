using System;
using System.Collections.Generic;

public class ObjectPairOverlapChecker
{
    private const int FirstIndex = 0;
    private const int NextIndexOffset = 1;

    public bool HasOverlap<T>(IReadOnlyList<T> objects, Func<T, T, bool> overlapCheck)
    {
        for (int i = FirstIndex; i < objects.Count; i++)
        {
            for (int j = i + NextIndexOffset; j < objects.Count; j++)
            {
                if (overlapCheck(objects[i], objects[j]))
                    return true;
            }
        }

        return false;
    }

    public bool HasOverlap<TFirst, TSecond>(IReadOnlyList<TFirst> firstObjects, IReadOnlyList<TSecond> secondObjects, Func<TFirst, TSecond, bool> overlapCheck)
    {
        foreach (TFirst first in firstObjects)
        {
            foreach (TSecond second in secondObjects)
            {
                if (overlapCheck(first, second))
                    return true;
            }
        }

        return false;
    }
}