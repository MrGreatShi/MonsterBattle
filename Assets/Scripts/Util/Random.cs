using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Random 
{
    public static float Range(float min, float max)
    {
        return UnityEngine.Random.Range(min, max);
    }
    /// <summary>
    /// 返回一个随机布尔值，概率为指定的概率值（默认为0.5）。
    /// </summary>
    /// <param name="probability"></param>
    /// <returns></returns>
    public static bool GetRandomBool(float probability = 0.5f)
    {
        return UnityEngine.Random.value < probability;
    }
    // Returns a random subset of the given array with the specified count.
    public static T[] GetRandomSubset<T>(T[] array, int count)
    {
        if (count > array.Length)
        {
            return array; // Return the entire array if count exceeds its length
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
