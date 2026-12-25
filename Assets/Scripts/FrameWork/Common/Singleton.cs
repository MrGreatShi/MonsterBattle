using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton<T> where T : Object
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Resources.Load<T>(typeof(T).Name);
                if (_instance == null)
                {
                    Debug.LogError("Singleton instance of type " + typeof(T).Name + " not found in Resources.");
                }
            }
            return _instance;
        }
    }
}
