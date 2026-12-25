using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventBus : SingletonMono<EventBus>
{
    private readonly Dictionary<Type, Delegate> eventDic = new Dictionary<Type, Delegate>();
    public void Subscribe<T>(Action<T> callback) where T : struct
    {
        Type eventType = typeof(T);
        if (eventDic.TryGetValue(eventType, out Delegate existingDelegate))
        {
            eventDic[eventType] = Delegate.Combine(existingDelegate, callback);
        }
        else
        {
            eventDic[eventType] = callback;
        }
    }
    public void Unsubscribe<T>(Action<T> callback) where T : struct
    {
        Type eventType = typeof(T);
        if (eventDic.TryGetValue(eventType, out Delegate existingDelegate))
        {
            Delegate newDelegate = Delegate.Remove(existingDelegate, callback);
            if (newDelegate == null)
            {
                eventDic.Remove(eventType);
            }
            else
            {
                eventDic[eventType] = newDelegate;
            }
        }
    }
    public void Publish<T>(T eventData) where T : struct
    {
        Type eventType = typeof(T);
        if (eventDic.TryGetValue(eventType, out Delegate existingDelegate))
        {
            if (existingDelegate is Action<T> callback)
            {
                callback.Invoke(eventData);
            }
        }
    }
}
