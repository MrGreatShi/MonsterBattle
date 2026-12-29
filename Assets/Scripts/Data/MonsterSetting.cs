using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct MonsterAttributes
{
    public int Health;
    public int Attack;
    public int Defense;
}
public enum MonsterType
{
    Attcker,
    Defensor,
    Auxiliary,
    Control,
    Treatment,
}

[CreateAssetMenu(fileName = "MonsterSetting", menuName = "ScriptableObjects/MonsterSetting", order = 1)]
public class MonsterSetting : ScriptableObject
{
    public const int MaxStarLevel = 6;
    public string monsterName;
    public MonsterType monsterType;
    public string description;
    public MonsterAttributes[] attributes = new MonsterAttributes[MaxStarLevel + 1];
    public int Speed;
    public int MaxEnergy;
    public List<string> assetPath;
    public Skill skill_1;
    public Skill skill_2;
    public Skill skill_Ultimate;
}
public enum SkillTargetType
{
    None,
    Self,
    Ally,
    Enemy
}
[Serializable]
public class Skill
{
    public string Name;
    public Sprite Icon;
    public string Description;
    public int energyCost;
    public int cooldown;
    public SkillTargetType targetType;
    public bool IsUseTimeLimited;
    public int useTimeLimit;
    private int currentCooldown = 0;
    private int useTime = 0;
    public bool IsCdReady => currentCooldown <= 0;
    public bool HasUseTime => !IsUseTimeLimited || useTime < useTimeLimit;
    public bool IsAvailable => IsCdReady && HasUseTime;
    public void Reset()
    {
        currentCooldown = 0;
        useTime = 0;
    }
    public void UpdateCooldown()
    {
        if(currentCooldown > 0)
        {
            currentCooldown--;
        }
    }
    public void Claim()
    {
        currentCooldown = cooldown;
        if(IsUseTimeLimited)
        {
            useTime++;
        }
    }
}
