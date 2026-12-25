using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public static BuffManager Instance { get; private set; }
    private Dictionary<Monster, BuffHandler> buffHandlers = new Dictionary<Monster, BuffHandler>();
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    public void Reset()
    {
        Clear();
    }
    public BuffHandler GetBuffHandler(Monster monster)
    {
        if (!buffHandlers.ContainsKey(monster))
        {
            BuffHandler handler = monster.gameObject.AddComponent<BuffHandler>();
            buffHandlers.Add(monster, handler);
        }
        return buffHandlers[monster];
    }
    public void AttachBuff(BuffBase buff, int layer)
    {
        BuffHandler handler = GetBuffHandler(buff.Target);
        handler.AddBuff(buff, layer);
    }
    public void Clear()
    {
        foreach (var handler in buffHandlers.Values)
        {
            if (handler != null)
            {
                handler.ClearBuffs();
            }
        }
        buffHandlers.Clear();
    }
}
