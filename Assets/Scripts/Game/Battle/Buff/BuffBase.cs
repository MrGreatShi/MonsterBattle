using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public enum BuffType
{
    Buff,
    Debuff
}
[System.Flags]
public enum BuffTriggerType
{
    None = 0,       // 不会触发
    OnAdd = 1,        // 任何目标添加时触发
    OnMonsterActStart = 2,      // 任何目标行动开始时触发
    onMonsterActEnd = 4,        // 任何目标行动结束时触发
    OnCasterActStart = 8,   // 施法者行动开始时触发
    OnCasterActEnd = 16,     // 施法者行动结束时触发
    OnTargetActStart = 32,   // 目标行动开始时触发
    OnTargetActEnd = 64,     // 目标行动结束时触发
    OnRoundStart = 128,        // 回合开始时触发
    OnRoundEnd = 256         // 回合结束时触发
}
public enum BuffRemoveType
{
    None,       // 不会自然消失
    OnMonsterActStart,      // 任何目标行动开始时
    onMonsterActEnd,        // 任何目标行动结束时
    OnCasterActStart,   // 施法者行动开始时消失
    OnCasterActEnd,     // 施法者行动结束时消失
    OnTargetActStart,   // 目标行动开始时消失
    OnTargetActEnd,     // 目标行动结束时消失
    OnRoundStart,        // 回合开始时消失
    OnRoundEnd         // 回合结束时消失
}

public abstract class BuffBase : ScriptableObject
{
    public string buffName;
    public Sprite icon;
    public string description;
    public BuffType type;
    public BuffTriggerType triggerType;
    [FormerlySerializedAs("removeMethods")]
    public BuffRemoveType buffRemoveType;
    public int defaultDuration;
    public int maxLayer; 
    public bool canBePurified;
    public bool refreshDurationOnLayerChange;
    public bool removeOneLayerOnTimeUp;
    public bool clearOnCasterDie;
    public bool clearOnTargetDie;
    protected int layer;
    public int Layer => layer;
    protected int duration;
    public int Duration => duration;
    private Monster caster;
    public Monster Caster => caster;
    private Monster target;
    public Monster Target => target;

    public void InitializeRuntime(Monster caster, Monster target, int initialLayer)
    {
        if (target == null)
        {
            throw new System.ArgumentNullException(nameof(target));
        }
        if (maxLayer < 1)
        {
            throw new System.InvalidOperationException($"Buff '{buffName}' must have maxLayer of at least 1.");
        }

        this.caster = caster;
        this.target = target;
        layer = Mathf.Clamp(initialLayer, 1, maxLayer);
        duration = defaultDuration;
    }
    internal void UpdateCaster(Monster caster)
    {
        this.caster = caster;
    }
    public void ModifyLayer(int change)
    {
        int newLayer = Mathf.Clamp(layer + change, 0, maxLayer);
        if (newLayer <= 0)
        {
            BuffManager.Instance.GetBuffHandler(Target).RemoveBuff(buffName);
        }
        if(newLayer != layer)
        {
            int layerChange = newLayer - layer;
            layer = newLayer;
            OnBuffModifyLayer(layerChange);
            if(refreshDurationOnLayerChange)
            {
                duration = defaultDuration;
            }
        } 
    }
    public virtual void OnBuffAttached()
    {
        if ((triggerType & BuffTriggerType.OnAdd) != 0)
        {
            OnBuffAdded();
        }
        if ((triggerType & BuffTriggerType.OnMonsterActStart) != 0)
            EventBus.Instance.Subscribe<ActionTurnStartEvent>(OnMonsterActStart);
        if ((triggerType & BuffTriggerType.onMonsterActEnd) != 0)
            EventBus.Instance.Subscribe<ActionTurnEndEvent>(OnMonsterActEnd);
        if ((triggerType & BuffTriggerType.OnCasterActStart) != 0)
            EventBus.Instance.Subscribe<ActionTurnStartEvent>(OnCasterActStart);
        if ((triggerType & BuffTriggerType.OnCasterActEnd) != 0)
            EventBus.Instance.Subscribe<ActionTurnEndEvent>(OnCasterActEnd);
        if ((triggerType & BuffTriggerType.OnTargetActStart) != 0)
            EventBus.Instance.Subscribe<ActionTurnStartEvent>(OnTargetActStart);
        if ((triggerType & BuffTriggerType.OnTargetActEnd) != 0)
            EventBus.Instance.Subscribe<ActionTurnEndEvent>(OnTargetActEnd);
        if ((triggerType & BuffTriggerType.OnRoundStart) != 0)
            EventBus.Instance.Subscribe<RoundStartEvent>(OnRoundStart);
        if ((triggerType & BuffTriggerType.OnRoundEnd) != 0)
            EventBus.Instance.Subscribe<RoundEndEvent>(OnRoundEnd);
        switch (buffRemoveType)
        {
            case BuffRemoveType.OnMonsterActStart:
                EventBus.Instance.Subscribe<ActionTurnStartEvent>(OnBuffRemoveOnMonsterActStart);
                break;
            case BuffRemoveType.onMonsterActEnd:
                EventBus.Instance.Subscribe<ActionTurnEndEvent>(OnBuffRemoveOnMonsterActEnd);
                break;
            case BuffRemoveType.OnCasterActStart:
                EventBus.Instance.Subscribe<ActionTurnStartEvent>(OnBuffRemoveOnCasterActStart);
                break;
            case BuffRemoveType.OnCasterActEnd:
                EventBus.Instance.Subscribe<ActionTurnEndEvent>(OnBuffRemoveOnCasterActEnd);
                break;
            case BuffRemoveType.OnTargetActStart:
                EventBus.Instance.Subscribe<ActionTurnStartEvent>(OnBuffRemoveOnTargetActStart);
                break;
            case BuffRemoveType.OnTargetActEnd:
                EventBus.Instance.Subscribe<ActionTurnEndEvent>(OnBuffRemoveOnTargetActEnd);
                break;
            case BuffRemoveType.OnRoundStart:
                EventBus.Instance.Subscribe<RoundStartEvent>(OnBuffRemoveOnRoundStart);
                break;
            case BuffRemoveType.OnRoundEnd:
                EventBus.Instance.Subscribe<RoundEndEvent>(OnBuffRemoveOnRoundEnd);
                break;
        }
    }
    public virtual void OnBuffModifyLayer(int change)
    {

    }
    public virtual void OnBuffAdded()
    {
        
    }
    public virtual void OnBuffRemove()
    {
        if ((triggerType & BuffTriggerType.OnMonsterActStart) != 0)
            EventBus.Instance.Unsubscribe<ActionTurnStartEvent>(OnMonsterActStart);
        if ((triggerType & BuffTriggerType.onMonsterActEnd) != 0)
            EventBus.Instance.Unsubscribe<ActionTurnEndEvent>(OnMonsterActEnd);
        if ((triggerType & BuffTriggerType.OnCasterActStart) != 0)
            EventBus.Instance.Unsubscribe<ActionTurnStartEvent>(OnCasterActStart);
        if ((triggerType & BuffTriggerType.OnCasterActEnd) != 0)
            EventBus.Instance.Unsubscribe<ActionTurnEndEvent>(OnCasterActEnd);
        if ((triggerType & BuffTriggerType.OnTargetActStart) != 0)
            EventBus.Instance.Unsubscribe<ActionTurnStartEvent>(OnTargetActStart);
        if ((triggerType & BuffTriggerType.OnTargetActEnd) != 0)
            EventBus.Instance.Unsubscribe<ActionTurnEndEvent>(OnTargetActEnd);
        if ((triggerType & BuffTriggerType.OnRoundStart) != 0)
            EventBus.Instance.Unsubscribe<RoundStartEvent>(OnRoundStart);
        if ((triggerType & BuffTriggerType.OnRoundEnd) != 0)
            EventBus.Instance.Unsubscribe<RoundEndEvent>(OnRoundEnd);
        switch (buffRemoveType)
        {
            case BuffRemoveType.OnMonsterActStart:
                EventBus.Instance.Unsubscribe<ActionTurnStartEvent>(OnBuffRemoveOnMonsterActStart);
                break;
            case BuffRemoveType.onMonsterActEnd:
                EventBus.Instance.Unsubscribe<ActionTurnEndEvent>(OnBuffRemoveOnMonsterActEnd);
                break;
            case BuffRemoveType.OnCasterActStart:
                EventBus.Instance.Unsubscribe<ActionTurnStartEvent>(OnBuffRemoveOnCasterActStart);
                break;
            case BuffRemoveType.OnCasterActEnd:
                EventBus.Instance.Unsubscribe<ActionTurnEndEvent>(OnBuffRemoveOnCasterActEnd);
                break;
            case BuffRemoveType.OnTargetActStart:
                EventBus.Instance.Unsubscribe<ActionTurnStartEvent>(OnBuffRemoveOnTargetActStart);
                break;
            case BuffRemoveType.OnTargetActEnd:
                EventBus.Instance.Unsubscribe<ActionTurnEndEvent>(OnBuffRemoveOnTargetActEnd);
                break;
            case BuffRemoveType.OnRoundStart:
                EventBus.Instance.Unsubscribe<RoundStartEvent>(OnBuffRemoveOnRoundStart);
                break;
            case BuffRemoveType.OnRoundEnd:
                EventBus.Instance.Unsubscribe<RoundEndEvent>(OnBuffRemoveOnRoundEnd);
                break;
        }
    }
    public virtual void OnMonsterActStart(ActionTurnStartEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnMonsterActStart}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnMonsterActEnd(ActionTurnEndEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnMonsterActEnd}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnCasterActStart(ActionTurnStartEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnCasterActStart}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnCasterActEnd(ActionTurnEndEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnCasterActEnd}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnTargetActStart(ActionTurnStartEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnTargetActStart}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnTargetActEnd(ActionTurnEndEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnTargetActEnd}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnRoundStart(RoundStartEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnRoundStart}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnRoundEnd(RoundEndEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnRoundEnd}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnBuffRemoveOnMonsterActStart(ActionTurnStartEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnBuffRemoveOnMonsterActStart}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnBuffRemoveOnMonsterActEnd(ActionTurnEndEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnBuffRemoveOnMonsterActEnd}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnBuffRemoveOnCasterActStart(ActionTurnStartEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnBuffRemoveOnCasterActStart}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnBuffRemoveOnCasterActEnd(ActionTurnEndEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnBuffRemoveOnCasterActEnd}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnBuffRemoveOnTargetActStart(ActionTurnStartEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnBuffRemoveOnTargetActStart}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnBuffRemoveOnTargetActEnd(ActionTurnEndEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnBuffRemoveOnTargetActEnd}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnBuffRemoveOnRoundStart(RoundStartEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnBuffRemoveOnRoundStart}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
    public virtual void OnBuffRemoveOnRoundEnd(RoundEndEvent e)
    {
        Debug.LogWarning($"[{buffName}] {{OnBuffRemoveOnRoundEnd}} 该 Buff 效果已调用但未被实现，请检查是否正确继承 BuffBase 并实现该方法。");
    }
}
