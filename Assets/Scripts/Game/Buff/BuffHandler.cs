using System.Collections.Generic;
using UnityEngine;

public class BuffHandler : MonoBehaviour
{
    private Dictionary<string, BuffBase> activeBuffs;

    void Awake()
    {
        activeBuffs = new Dictionary<string, BuffBase>();
    }
    public List<BuffBase> GetAllBuffs()
    {
        return new List<BuffBase>(activeBuffs.Values);
    }

    public void AddBuff(BuffBase buff, int layer)
    {
        if (activeBuffs.TryGetValue(buff.buffName, out BuffBase existingBuff))
        {
            existingBuff.ModifyLayer(layer);
            if (buff != existingBuff)
            {
                Destroy(buff);
            }
        }
        else
        {
            activeBuffs.Add(buff.buffName, buff);
            buff.OnBuffAttached();
        }
        buff.Target.UpdateBuffs();
    }
    public void ModifyBuffLayer(string buffName, int change)
    {
        if (activeBuffs.TryGetValue(buffName, out BuffBase buff))
        {
            buff.ModifyLayer(change);
        }
        buff.Target.UpdateBuffs();
    }
    public void RemoveBuff(string buffName)
    {
        if (activeBuffs.TryGetValue(buffName, out BuffBase buff))
        {
            buff.OnBuffRemove();
            activeBuffs.Remove(buffName);
        }
        buff.Target.UpdateBuffs();
    }
    public void ClearBuffs()
    {
        foreach (var buff in activeBuffs.Values)
        {
            buff.OnBuffRemove();
        }
        activeBuffs.Clear();
        gameObject.GetComponent<Monster>().UpdateBuffs();
    }
}
