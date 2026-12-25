using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Random 
{
    public static bool GetRandomBool(float probability = 0.5f)
    {
        return UnityEngine.Random.value < probability;
    }
    // Returns a random subset of the given array with the specified count.
    public static T[] GetRandomSubset<T>(T[] array, int count)
    {
        if (count > array.Length)
        {
            Debug.LogError("Count cannot be greater than the length of the array.");
            return null;
        }

        List<T> list = new List<T>(array);
        T[] result = new T[count];

        for (int i = 0; i < count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, list.Count);
            result[i] = list[randomIndex];
            list.RemoveAt(randomIndex); // Remove the selected item to avoid duplicates
        }

        return result;
    }
}
