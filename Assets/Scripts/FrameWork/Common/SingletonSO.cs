using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class SingletonSO<T> : ScriptableObject where T : SingletonSO<T>
{
    private static readonly string Address = typeof(T).Name;
    private static readonly ResourceAcqHandler<T> Handler = new ResourceAcqHandler<T>();

    public static bool IsLoaded => Handler.TryGetLoaded(Address, out _);

    public static T Instance
    {
        get
        {
            if (Handler.TryGetLoaded(Address, out T asset))
                return asset;

            throw new InvalidOperationException(
                $"Addressable '{Address}' is not ready. Await {Address}.LoadAsync() before accessing Instance.");
        }
    }

    public static async UniTask<T> LoadAsync()
    {
        if (Handler.TryGetLoaded(Address, out T cached))
            return cached;

        Application.quitting -= Release;
        Application.quitting += Release;
        T asset;
        try
        {
            asset = await Handler.LoadAsync(Address);
        }
        catch (Exception ex) when (!(ex is OperationCanceledException))
        {
            throw new InvalidOperationException($"Failed to load Addressable '{Address}'.", ex);
        }

        if (asset == null)
            throw new OperationCanceledException($"Addressable '{Address}' was released during loading.");

        return asset;
    }

    public static void Release()
    {
        Application.quitting -= Release;
        Handler.Release(Address);
    }
}
