using System.Collections.Generic;

public static class Select 
{
    public static Monster MonsterWithLeastHealth(this List<Monster> monsters)
    {
        Monster result = null;
        foreach (var monster in monsters)
        {
            if (monster.IsAlive && (result == null || monster.Health < result.Health))
            {
                result = monster;
            }
        }
        return result;
    }
    public static Monster MonsterWithLeastHealthPercentage(this List<Monster> monsters)
    {
        Monster result = null;
        float leastHealthPercentage = 1.1f;
        foreach (var monster in monsters)
        {
            if (monster.IsAlive && (result == null || monster.Health/monster.MaxHealth < leastHealthPercentage))
            {
                result = monster;
                leastHealthPercentage = monster.Health/monster.MaxHealth;
            }
        }
        return result;
    }
    public static Monster MonsterWithMaxAttack(this List<Monster> monsters)
    {
        Monster result = null;
        foreach (var monster in monsters)
        {
            if (monster.IsAlive && (result == null || monster.Attack > result.Attack))
            {
                result = monster;
            }
        }
        return result;
    }
}
