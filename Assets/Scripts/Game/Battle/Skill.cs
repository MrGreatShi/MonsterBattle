using System;
using UnityEngine;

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
    public int CurrentCooldown => currentCooldown;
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
        currentCooldown = cooldown + 1;
        if(IsUseTimeLimited)
        {
            useTime++;
        }
    }
    internal Skill CreateRuntimeCopy()
    {
        return new Skill
        {
            Name = Name,
            Icon = Icon,
            Description = Description,
            energyCost = energyCost,
            cooldown = cooldown,
            targetType = targetType,
            IsUseTimeLimited = IsUseTimeLimited,
            useTimeLimit = useTimeLimit
        };
    }
}
