using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class CubeMonster : Monster
{
    public override bool CanUseSkill_1()
    {
        return skill_1_cooldown == 0 ;
    }
    public override bool CanUseSkill_2()
    {
        return skill_2_cooldown == 0 ;
    }
    public override bool CanUseUltimateSkill()
    {
        return ultimate_skill_cooldown == 0 && energy >= 2;
    }
    public override void ApplySkill_1(Monster target)
    {
        base.ApplySkill_1(target);
        target.TakeDamege(attack);
    }
    public override void ApplySkill_2(Monster target)
    {
        base.ApplySkill_2(target);
        List<Monster> allMonsters = BattleSession.Instance.GetAllMonsterEnemies(isAlly);
        allMonsters.Remove(target); // Exclude the primary target from the random selection
        Monster[] targets = Random.GetRandomSubset<Monster>(allMonsters.ToArray(), 2);
        foreach (var monster in targets)
        {
            monster.TakeDamege(attack);
        }
        target.TakeDamege(attack);
    }
    public override void ApplyUltimateSkill(Monster target)
    {
        base.ApplyUltimateSkill(target);
        List<Monster> allMonsters = BattleSession.Instance.GetAllMonsterEnemies(isAlly);
        foreach (var monster in allMonsters)
        {
            monster.TakeDamege(attack * 2);
        }
        energy -= 2; // Consume 2 energy for ultimate skill
    }
}
