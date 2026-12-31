using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public sealed class SphereMonster : Monster
{
    [SerializeField] private Buff_Heal_Attack_Based buff_heal_asset;

    public async override UniTask ApplySkill_1(Monster target)
    {
        await base.ApplySkill_1(target);
        target.TakeDamege(Attack, this);
        await UniTask.Delay(1000);
    }
    public async override UniTask ApplySkill_2(Monster target)
    {
        await base.ApplySkill_2(target);
        target.Heal(Attack, this, true);
        Monster leastHealthMonster = BattleSession.Instance.GetAllMonsterAllies(IsAlly).MonsterWithLeastHealthPercentage();
        if (leastHealthMonster != null)
        {
            BuffManager.Instance.AttachBuff(buff_heal_asset, this, leastHealthMonster, 1);
        }  
        await UniTask.Delay(1000);
    }
    public async override UniTask ApplyUltimateSkill(Monster target)
    {
        await base.ApplyUltimateSkill(target);
        List<Monster> allMonsters = BattleSession.Instance.GetAllMonsterAllies(IsAlly);
        foreach (var monster in allMonsters)
        {
            monster.Heal(Attack * 2, this, true);
        }
        await UniTask.Delay(1000);       
    }
}
