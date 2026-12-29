using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Buff_Heal : BuffBase
{
    public override void OnTargetActStart(ActionTurnStartEvent e)
    {
        if(e.monster != Target)
        {
            return;
        }
        Target.Heal(Caster.Attack * Layer * 2);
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
            if(removeOneLayerOnTimeUp)
            {
                ModifyLayer(-1);
            }
            else
            {
                BuffManager.Instance.GetBuffHandler(Target).RemoveBuff(buffName);
            }
        }
    }
}
