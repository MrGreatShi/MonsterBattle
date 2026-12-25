using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereMonster : Monster
{
    [SerializeField] private Buff_Heal buff_heal_asset;
    public override void ApplySkill_1(Monster target)
    {
        base.ApplySkill_1(target);
        target.Heal(attack);
    }
    public override void ApplySkill_2(Monster target)
    {
        base.ApplySkill_2(target);
        target.TakeDamege(attack);
        Monster leastHealthMonster = BattleSession.Instance.GetAllMonsterAllies(isAlly).MonsterWithLeatHealth();
        if (leastHealthMonster != null)
        {
            Buff_Heal healBuff = Instantiate(buff_heal_asset);
            healBuff.InitializeRuntime(this, leastHealthMonster, 1);
            BuffManager.Instance.AttachBuff(healBuff, 1);
        }  
    }
    public override void ApplyUltimateSkill(Monster target)
    {
        base.ApplyUltimateSkill(target);
        energy -= 2; // Consume 2 energy for ultimate skill
        List<Monster> allMonsters = BattleSession.Instance.GetAllMonsterAllies(isAlly);
        foreach (var monster in allMonsters)
        {
            monster.Heal(attack * 2);
        }       
    }
}
