using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ActionController
{
    private Monster forcedMonsterInAction;
    private List<Monster> monstersWaitingInRound;
    public bool IsFinished => forcedMonsterInAction == null && monstersWaitingInRound.Count == 0;
    public ActionController()
    {
        forcedMonsterInAction = null;
        monstersWaitingInRound = new List<Monster>();
    }
    public IEnumerable<Monster> GetMonstersWaitingInRound()
    {
        IEnumerable<Monster> waitingMonsters = new List<Monster>(monstersWaitingInRound);
        if(forcedMonsterInAction != null)
        {
            waitingMonsters = new List<Monster> { forcedMonsterInAction }.Concat(waitingMonsters);
        }
        return waitingMonsters;
    }
    public void ResetRound(List<Monster> monstersInBattle)
    {
        monstersWaitingInRound.Clear();
        for(int i = monstersInBattle.Count - 1; i >= 0; i--)
        {
            if(monstersInBattle[i].IsAlive)
            {
                monstersWaitingInRound.Add(monstersInBattle[i]);
            }
        }
    }
    public bool GetNextMonsterInAction(out Monster nextMonster)
    {
        if(forcedMonsterInAction != null)
        {
            nextMonster = forcedMonsterInAction;
            forcedMonsterInAction = null; // Reset after use
            return true;
        }
        if(monstersWaitingInRound.Count > 0)
        {
            nextMonster = monstersWaitingInRound[0];
            monstersWaitingInRound.RemoveAt(0);
            return true;
        }
        nextMonster = null;
        return false;
    }
    public void Sort()
    {
        monstersWaitingInRound.Sort((a, b) =>
        {
            if(a.Speed == b.Speed)
            {
                if(a.Health == b.Health)
                {
                    if(a.Attack == b.Attack)
                    {
                        return Random.GetRandomBool()? -1 : 1; // They are equal in Speed, Health, and Attack
                    }
                    return b.Attack.CompareTo(a.Attack); // They are equal in Speed and Health, bigger Attack goes first
                }
                return b.Health.CompareTo(a.Health); // Sort in descending order of Health, bigger Health goes first
            }
            return b.Speed.CompareTo(a.Speed); // Sort in descending order of Speed, bigger Speed goes first
        });
    }
    public void RemoveMonsterFromWaiting(Monster monster)
    {
        monstersWaitingInRound.Remove(monster);
    }
    public void AddMonsterToWaiting(Monster monster)
    {
        if(!monstersWaitingInRound.Contains(monster) && monster.Speed <= monstersWaitingInRound[0].Speed)
        {
            monstersWaitingInRound.Add(monster);
        }
    }
    public void ForceNextMonsterInAction(Monster monster)
    {
        if(forcedMonsterInAction != null)
        {
            Debug.LogWarning($"A monster ({forcedMonsterInAction.Name}) is already forced to act next. Overriding with {monster.Name}.");
        }
        if(monstersWaitingInRound.Contains(monster))
        {
            monstersWaitingInRound.Remove(monster);
        }
        forcedMonsterInAction = monster;
    }
}
