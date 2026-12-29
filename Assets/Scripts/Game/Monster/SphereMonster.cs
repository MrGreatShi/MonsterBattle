using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class SphereMonster : Monster
{
    [SerializeField] private Buff_Heal buff_heal_asset;

    public async override UniTask ApplySkill_1(Monster target)
    {
        await base.ApplySkill_1(target);
        target.TakeDamege(Attack);
    }
    public async override UniTask ApplySkill_2(Monster target)
    {
        await base.ApplySkill_2(target);
        target.TakeDamege(Attack);
        Monster leastHealthMonster = BattleSession.Instance.GetAllMonsterAllies(IsAlly).MonsterWithLeatHealth();
        if (leastHealthMonster != null)
        {
            Buff_Heal healBuff = Instantiate(buff_heal_asset);
            healBuff.InitializeRuntime(this, leastHealthMonster, 1);
            BuffManager.Instance.AttachBuff(healBuff, 1);
        }  
    }
    public async override UniTask ApplyUltimateSkill(Monster target)
    {
        await base.ApplyUltimateSkill(target);
        List<Monster> allMonsters = BattleSession.Instance.GetAllMonsterAllies(IsAlly);
        foreach (var monster in allMonsters)
        {
            monster.Heal(Attack * 2);
        }       
    }
}
