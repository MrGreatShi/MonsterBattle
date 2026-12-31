using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Buff_Heal_Attack_Based : BuffBase
{
    [SerializeField] private float coefficientPerLayer = 2f;
    public override void OnTargetActStart(ActionTurnStartEvent e)
    {
        if(e.monster != Target)
        {
            return;
        }
        Target.Heal(Mathf.CeilToInt(Caster.Attack * Layer * coefficientPerLayer), Caster, false);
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
            BuffManager.Instance.GetBuffHandler(Target).ModifyBuffLayer(buffName, -1);
        }
        else
        {
            Target.UpdateBuffs();
        }
    }
}
