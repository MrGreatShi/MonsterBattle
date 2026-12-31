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
    public Sprite monsterIcon;
    public MonsterType monsterType;
    public string description;
    public MonsterAttributes[] attributes = new MonsterAttributes[MaxStarLevel + 1];
    public int Speed;
    public int MaxEnergy;
    public float criticalChance;
    public float antiCriticalChance;
    public float criticalDamageMultiplier = 1.5f;
    public float antiCriticalDamageMultiplier = 0.1f;
    public List<string> assetPath;
    public Skill skill_1;
    public Skill skill_2;
    public Skill skill_Ultimate;
}

