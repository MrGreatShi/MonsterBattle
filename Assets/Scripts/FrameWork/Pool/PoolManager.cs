using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class PoolManager : SingletonMono<PoolManager>
{
    private ResourceAcqHandler<GameObject> resourceHandler = new ResourceAcqHandler<GameObject>();
    private Dictionary<string, SimpleObjectPool> poolDic = new Dictionary<string, SimpleObjectPool>();
    private readonly Dictionary<string, UniTaskCompletionSource<SimpleObjectPool>> pendingPools =
        new Dictionary<string, UniTaskCompletionSource<SimpleObjectPool>>();
    public UniTask<SimpleObjectPool> GetPool(string prefabName, int initialSize = 10)
    {
        if (poolDic.TryGetValue(prefabName, out SimpleObjectPool pool))
        {
            return UniTask.FromResult(pool);
        }

        if (pendingPools.TryGetValue(prefabName, out var pending))
        {
            return pending.Task;
        }

        var completion = new UniTaskCompletionSource<SimpleObjectPool>();
        pendingPools.Add(prefabName, completion);
        CreatePoolAsync(prefabName, initialSize, completion).Forget();

        return completion.Task;
    }

    private async UniTask CreatePoolAsync(
        string prefabName,
        int initialSize,
        UniTaskCompletionSource<SimpleObjectPool> completion)
    {
        try
        {
            GameObject prefab = await resourceHandler.LoadAsync(prefabName);
            if (prefab == null)
            {
                throw new InvalidOperationException(
                    $"Addressable '{prefabName}' returned no asset.");
            }

            GameObject poolObj = new GameObject(prefabName + "_Pool");
            SimpleObjectPool newPool = poolObj.AddComponent<SimpleObjectPool>();
            newPool.Initialize(prefab, initialSize);
            poolDic[prefabName] = newPool;

            completion.TrySetResult(newPool);
        }
        catch (Exception ex)
        {
            completion.TrySetException(ex);
        }
        finally
        {
            pendingPools.Remove(prefabName);
        }
    }
    public void ReleasePool(string prefabName)
    {
        if (poolDic.TryGetValue(prefabName, out SimpleObjectPool pool))
        {
            Destroy(pool.gameObject);
            poolDic.Remove(prefabName);
            resourceHandler.Release(prefabName);
        }
    }
}
