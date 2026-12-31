using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Object = UnityEngine.Object;

public class ResourceAcqHandler<T> where T : Object
{
    // 同一 handler 对同一地址只持有一份引用，重复访问复用已加载资源。
    private readonly Dictionary<string, object> requests = new Dictionary<string, object>();

    public async UniTask<T> LoadAsync(string resName)
    {
        if (string.IsNullOrWhiteSpace(resName))
        {
            throw new ArgumentException("Resource address cannot be null or empty.", nameof(resName));
        }

        if (requests.TryGetValue(resName, out object existingRequest))
        {
            return existingRequest as T;
        }

        object request = new object();
        requests.Add(resName, request);
        Object asset;
        try
        {
            asset = await AAManager.Instance.LoadAssetAsync(resName);
        }
        catch
        {
            if (!requests.TryGetValue(resName, out object pending) || !ReferenceEquals(pending, request))
            {
                return null;
            }
            requests.Remove(resName);
            throw;
        }

        // 已撤回的请求不再持有引用，不能因类型不匹配而重复释放。
        if (!requests.TryGetValue(resName, out object current) || !ReferenceEquals(current, request))
        {
            return null;
        }

        if (asset is T resource)
        {
            requests[resName] = resource;
            return resource;
        }

        Release(resName);
        throw new InvalidOperationException(
            $"Addressable '{resName}' did not load an asset of type {typeof(T).Name}.");
    }

    public bool Release(string resName, bool afterDestroy = false)
    {
        if (!requests.Remove(resName))
        {
            return false;
        }

        if (afterDestroy)
        {
            ReleaseResourceAfterDestroy(resName).Forget();
            return true;
        }

        return AAManager.Instance.Release(resName);
    }

    private static async UniTask ReleaseResourceAfterDestroy(string resName)
    {
        // 立即移除请求，但等 Unity 销毁实例后再归还它持有的引用。
        await UniTask.NextFrame();
        AAManager.Instance.Release(resName);
    }
}
