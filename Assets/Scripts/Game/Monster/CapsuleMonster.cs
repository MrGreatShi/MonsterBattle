using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using Unity.VisualScripting;
using System.Linq;

public sealed class CapsuleMonster : Monster
{
    [SerializeField] private Buff_Poison_Attack_Based poison;
    public async override UniTask ApplySkill_1(Monster target)
    {
        await base.ApplySkill_1(target);
        BuffManager.Instance.AttachBuff(poison, this, target, 2);
        await UniTask.Delay(1000);
    }
    public async override UniTask ApplySkill_2(Monster target)
    {
        await base.ApplySkill_2(target);
        List<Monster> allMonsters = BattleSession.Instance.GetAllMonsterEnemies(IsAlly);
        allMonsters.Remove(target); // Exclude the primary target from the random selection
        Monster[] targets = Random.GetRandomSubset<Monster>(allMonsters.ToArray(), 2);
        foreach (var monster in targets)
        {
            BuffManager.Instance.AttachBuff(poison, this, monster, 1);
        }
        BuffManager.Instance.AttachBuff(poison, this, target, 1);
        await UniTask.Delay(1000);
    }
    public async override UniTask ApplyUltimateSkill(Monster target)
    {
        await base.ApplyUltimateSkill(target);
        List<Monster> allMonsters = BattleSession.Instance.GetAllMonsterEnemies(IsAlly);
        foreach (var monster in allMonsters)
        {
            BuffManager.Instance.AttachBuff(poison, this, monster, 1);
        }
        foreach (var monster in allMonsters)
        {
            if (BuffManager.Instance.GetBuffInfo(monster, poison.buffName, out BuffBase existingBuff))
            {
                monster.TakeDamege(
                    Mathf.CeilToInt(Attack * existingBuff.Layer * 0.5f), 
                    this, 
                    DamageType.Indirect);
            }
        }
        await UniTask.Delay(1000);
    }
}
