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
        ClearAll();
    }
    public BuffHandler GetBuffHandler(Monster monster)
    {
        if (!buffHandlers.ContainsKey(monster))
        {
            BuffHandler handler = monster.gameObject.GetComponent<BuffHandler>();
            if (handler == null)
            {
                handler = monster.gameObject.AddComponent<BuffHandler>();
            }
            buffHandlers.Add(monster, handler);
        }
        return buffHandlers[monster];
    }
    public void AttachBuff(BuffBase buff, Monster caster, Monster target, int layer)
    {
        BuffBase runtimeBuff = Instantiate(buff);
        runtimeBuff.InitializeRuntime(caster, target, layer);

        BuffHandler handler = GetBuffHandler(target);
        handler.AddBuff(runtimeBuff, layer);
    }
    public bool GetBuffInfo(Monster monster, string buffName, out BuffBase buff)
    {
        buff = null;
        if (buffHandlers.TryGetValue(monster, out BuffHandler handler))
        {
            buff = handler.GetBuff(buffName);
            return buff != null;
        }
        return false;
    }
    public void Clear(Monster monster, bool clearOnDeath = false)
    {
        if (buffHandlers.TryGetValue(monster, out BuffHandler handler))
        {
            
            handler.ClearBuffs(clearOnDeath);
            if(!clearOnDeath)
            {
                buffHandlers.Remove(monster);
            }
        }
    }
    public void ClearAll()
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
