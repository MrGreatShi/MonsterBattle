using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Select 
{
    public static Monster MonsterWithLeatHealth(this List<Monster> monsters)
    {
        Monster leastHealthMonster = null;
        foreach (var monster in monsters)
        {
            if (leastHealthMonster == null || monster.health < leastHealthMonster.health)
            {
                leastHealthMonster = monster;
            }
        }
        return leastHealthMonster;
    }
    public static Monster MonsterWithMaxAttack(this List<Monster> monsters)
    {
        Monster mostHealthMonster = null;
        foreach (var monster in monsters)
        {
            if (mostHealthMonster == null || monster.attack > mostHealthMonster.attack)
            {
                mostHealthMonster = monster;
            }
        }
        return mostHealthMonster;
    }
}
