using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleObjectPool : MonoBehaviour
{
    private GameObject prefab;
    private Queue<GameObject> pool = new Queue<GameObject>();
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
        obj.transform.SetParent(transform);
        PooledObject poolObj = obj.AddComponent<PooledObject>();
        poolObj.pool = this;

        obj.SetActive(false);
        pool.Enqueue(obj);
    }
    public GameObject GetObject()
    {
        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            obj.SetActive(true);
            return obj;
        }
        else
        {
            CreateOne();
            GameObject obj = pool.Dequeue();
            return obj;
        }
    }
    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.SetParent(transform);
        pool.Enqueue(obj);
    }
}
