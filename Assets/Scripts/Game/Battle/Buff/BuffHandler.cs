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
    public BuffBase GetBuff(string buffName)
    {
        if (activeBuffs.TryGetValue(buffName, out BuffBase buff))
        {
            return buff;
        }
        return null;
    }
    public void AddBuff(BuffBase buff, int layer)
    {
        if (activeBuffs.TryGetValue(buff.buffName, out BuffBase existingBuff))
        {
            existingBuff.UpdateCaster(buff.Caster);
            ModifyBuffLayer(buff.buffName, layer);
            if (buff != existingBuff)
            {
                Destroy(buff);
            }
        }
        else
        {
            activeBuffs.Add(buff.buffName, buff);
            buff.OnBuffAttached();
            buff.Target.UpdateBuffs();
        }
    }
    public void ModifyBuffLayer(string buffName, int change)
    {
        if (activeBuffs.TryGetValue(buffName, out BuffBase buff))
        {
            buff.ModifyLayer(change);
            // Removing the last layer already refreshes the panel in RemoveBuff.
            if (buff.Layer > 0)
            {
                buff.Target.UpdateBuffs();
            }
        }
    }
    public void RemoveBuff(string buffName)
    {
        if (activeBuffs.TryGetValue(buffName, out BuffBase buff))
        {
            buff.OnBuffRemove();
            activeBuffs.Remove(buffName);
            buff.Target.UpdateBuffs();
        }
    }
    public void ClearBuffs(bool clearOnDeath = false)
    {
        foreach (var buff in activeBuffs.Values)
        {
            buff.OnBuffRemove();
        }
        activeBuffs.Clear();
        gameObject.GetComponent<Monster>().UpdateBuffs();
    }
#if UNITY_EDITOR
    [ContextMenu("Print Active Buffs")]
    private void PrintActiveBuffs()
    {
        if (activeBuffs == null || activeBuffs.Count == 0)
        {
            Debug.Log($"[{name}] No active buffs.", this);
            return;
        }

        foreach (BuffBase buff in activeBuffs.Values)
        {
            string casterName = buff.Caster != null ? buff.Caster.Name : "None";
            Debug.Log(
                $"Name: {buff.buffName} Description: {buff.description} \nCaster: {casterName} Layer: {buff.Layer} Duration: {buff.Duration}",
                this);
        }
    }
#endif
}
