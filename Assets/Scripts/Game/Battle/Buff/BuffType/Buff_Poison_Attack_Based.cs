using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Buff_Poison_Attack_Based : BuffBase
{
    [SerializeField] private float coefficientPerLayer = 0.5f;
    public override void OnTargetActStart(ActionTurnStartEvent e)
    {
        if(e.monster != Target)
        {
            return;
        }
        Target.TakeDamege(
            Mathf.CeilToInt(Caster.Attack * Layer * coefficientPerLayer), 
            Caster, 
            DamageType.Indirect);
    }
    public override void OnBuffRemoveOnTargetActEnd(ActionTurnEndEvent e)
    {
        if(e.monster != Target)
        {
            return;
        }
        duration--;
        if(duration <= 0)
        {
            BuffManager.Instance.GetBuffHandler(Target).RemoveBuff(buffName);
        }
        else
        {
            Target.UpdateBuffs();
        }
    }
}
