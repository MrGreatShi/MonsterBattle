using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleObjectPool : MonoBehaviour
{
    private GameObject prefab;
    private readonly Queue<GameObject> pool = new Queue<GameObject>();
    private readonly HashSet<GameObject> available = new HashSet<GameObject>();
    public void Initialize(GameObject prefab, int initialSize)
    {
        this.prefab = prefab;
        for (int i = 0; i < initialSize; i++)
        {
            CreateOne();
        }
    }
    private void CreateOne()
    {
        GameObject obj = Instantiate(prefab);
        PooledObject poolObj = obj.AddComponent<PooledObject>();
        poolObj.pool = this;
        ReturnObject(obj);
    }
    public GameObject GetObject()
    {
        if (pool.Count == 0)
        {
            CreateOne();
        }

        GameObject obj = pool.Dequeue();
        available.Remove(obj);
        obj.SetActive(true);
        return obj;
    }
    public void ReturnObject(GameObject obj)
    {
        // Mark it before SetActive so OnDisable cannot enqueue it again.
        if (obj == null || !available.Add(obj)) return;

        obj.SetActive(false);
        obj.transform.SetParent(transform);
        pool.Enqueue(obj);
    }
}
