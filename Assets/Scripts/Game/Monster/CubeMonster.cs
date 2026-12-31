using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using Unity.VisualScripting;

public sealed class CubeMonster : Monster
{
    public async override UniTask ApplySkill_1(Monster target)
    {
        await base.ApplySkill_1(target);
        target.TakeDamege(Attack, this);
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
            monster.TakeDamege(Attack, this);
        }
        target.TakeDamege(Attack, this);
        await UniTask.Delay(1000);
    }
    public async override UniTask ApplyUltimateSkill(Monster target)
    {
        await base.ApplyUltimateSkill(target);
        List<Monster> allMonsters = BattleSession.Instance.GetAllMonsterEnemies(IsAlly);
        foreach (var monster in allMonsters)
        {
            monster.TakeDamege(Attack * 3, this);
        }
        await UniTask.Delay(1000);
    }
}
