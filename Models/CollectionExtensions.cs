using System;
using System.Collections.Generic;

static class CollectionExtensions
{
    public static bool HasItems<T>(this List<T>? items)
    {
        return items != null && items.Count > 0;
    }

    public static int CountGreaterThan(this List<int> numbers, int value)
    {
        int count = 0;

        foreach (int number in numbers)
        {
            if (number > value)
            {
                count++;
            }
        }

        return count;
    }
    public static List<T> TakeFirst<T>(this List<T> items, int count)
    {
        List<T> result = new List<T>();

        for (int i = 0; i < count && i < items.Count; i++)
        {
            result.Add(items[i]);
        }

        return result;
    }
}
