using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class PoolManager : SingletonMono<PoolManager>
{
    private ResourceAcqHandler<GameObject> resourceHandler = new ResourceAcqHandler<GameObject>();
    private Dictionary<string, SimpleObjectPool> poolDic = new Dictionary<string, SimpleObjectPool>();
    public async UniTask<SimpleObjectPool> GetPool(string prefabName,int initialSize = 10)
    {
        if (poolDic.TryGetValue(prefabName, out SimpleObjectPool pool))
        {
            return pool;
        }
        else
        {
            GameObject prefab = await resourceHandler.LoadAsync(prefabName);
            if (prefab != null)
            {
                GameObject poolObj = new GameObject(prefabName + "_Pool");
                SimpleObjectPool newPool = poolObj.AddComponent<SimpleObjectPool>();
                newPool.Initialize(prefab, initialSize); // Initialize with the specified size
                poolDic[prefabName] = newPool;
                return newPool;
            }
            else
            {
                Debug.LogError($"Prefab '{prefabName}' not found in Resources.");
                return null;
            }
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
