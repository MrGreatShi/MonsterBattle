using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct MonsterAttributes
{
    public int health;
    public int attack;
    public int defense;
}
public enum MonsterType
{
    Attcker,
    Defensor,
    Auxiliary,
    Control,
    Treatment,
}
[Serializable]
public struct SkillAttributes
{
    public string Name;
    public string Description;
    public SkillTargetType targetType;
    public int cooldown;
}
public enum SkillTargetType
{
    Self,
    Ally,
    Enemy
}
[CreateAssetMenu(fileName = "MonsterSetting", menuName = "ScriptableObjects/MonsterSetting", order = 1)]
public class MonsterSetting : ScriptableObject
{
    public const int MaxStarLevel = 6;
    public string monsterName;
    public MonsterType monsterType;
    public MonsterAttributes[] attributes = new MonsterAttributes[MaxStarLevel + 1];
    public int speed;
    public int maxEnergy;
    public List<string> assetPath;
    public string description;
    public SkillAttributes skill_1;
    public SkillAttributes skill_2;
    public SkillAttributes ultimate_skill;
}
