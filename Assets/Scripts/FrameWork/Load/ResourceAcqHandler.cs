using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Object = UnityEngine.Object;

public class ResourceAcqHandler<T> where T : Object
{
    // 同一 handler 对同一地址只持有一份引用，所有调用者等待同一结果。
    private sealed class Request
    {
        public readonly UniTaskCompletionSource<T> completion = new UniTaskCompletionSource<T>();
        public T asset;
    }

    private readonly Dictionary<string, Request> requests = new Dictionary<string, Request>();

    public bool TryGetLoaded(string resName, out T asset)
    {
        asset = requests.TryGetValue(resName, out Request request) ? request.asset : null;
        return asset != null;
    }

    public UniTask<T> LoadAsync(string resName)
    {
        if (string.IsNullOrWhiteSpace(resName))
            throw new ArgumentException("Resource address cannot be null or empty.", nameof(resName));

        if (requests.TryGetValue(resName, out Request existing))
            return existing.completion.Task;

        var request = new Request();
        requests.Add(resName, request);
        LoadRequestAsync(resName, request).Forget();
        return request.completion.Task;
    }

    private async UniTask LoadRequestAsync(string resName, Request request)
    {
        Object asset;
        try
        {
            asset = await AAManager.Instance.LoadAssetAsync(resName);
        }
        catch (Exception ex)
        {
            // 失败的句柄由 AAManager 释放，不能误删同名的新请求。
            if (requests.TryGetValue(resName, out Request pending) && pending == request)
            {
                requests.Remove(resName);
                request.completion.TrySetException(ex);
            }
            return;
        }

        if (!requests.TryGetValue(resName, out Request current) || current != request)
            return;

        if (!(asset is T resource))
        {
            requests.Remove(resName);
            AAManager.Instance.Release(resName);
            request.completion.TrySetException(new InvalidOperationException(
                $"Addressable '{resName}' did not load an asset of type {typeof(T).Name}."));
            return;
        }

        request.asset = resource;
        request.completion.TrySetResult(resource);
    }

    public bool Release(string resName, bool afterDestroy = false)
    {
        if (!requests.TryGetValue(resName, out Request request))
            return false;

        requests.Remove(resName);
        if (afterDestroy && request.asset != null)
        {
            ReleaseResourceAfterDestroy(resName).Forget();
            return true;
        }

        bool released = AAManager.Instance.Release(resName);
        // 其他 handler 仍可能持有底层加载，当前所有等待者应立即结束。
        request.completion.TrySetResult(null);
        return released;
    }

    private static async UniTask ReleaseResourceAfterDestroy(string resName)
    {
        await UniTask.NextFrame();
        AAManager.Instance.Release(resName);
    }
}
