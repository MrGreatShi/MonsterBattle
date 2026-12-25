using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Monster : MonoBehaviour
{
    [Header("基础属性")]
    [SerializeField] protected MonsterSetting setting;
    public string Name => setting.monsterName;
    protected int starLevel;
    public int StarLevel => starLevel;
    public int DefaultHealth => setting.attributes[starLevel].health;
    public int DefaultAttack => setting.attributes[starLevel].attack;
    public int DefaultDefense => setting.attributes[starLevel].defense;
    public int DefaultSpeed => setting.speed;
    public void Init(int starLevel)
    {
        if(starLevel < 0 || starLevel >= MonsterSetting.MaxStarLevel)
        {
            Debug.LogError($"Invalid star level {starLevel} for monster {setting.monsterName}");
            return;
        }
        this.starLevel = starLevel;
    }

    #region 战斗场景

    [Header("战斗信息")]
    protected MonsterInfoPanel infoPanel;
    protected bool isInited = false;
    public int health { get; protected set; }
    public int attack { get; protected set; }
    public int defense { get; protected set; }
    public int speed { get; protected set; }
    public int energy { get; protected set; }
    public int maxEnergy { get; protected set; }
    protected int skill_1_cooldown;
    protected int skill_2_cooldown;
    protected int ultimate_skill_cooldown;
    protected bool isAlive = true;
    protected bool isAlly;
    public bool IsAlive => isAlive;
    public bool IsAlly => isAlly;
    public bool IsHostile(Monster other) => isAlly != other.isAlly;
    public virtual void Init(int starLevel, bool isAlly)
    {
        if(isInited)
        {
            Debug.LogWarning("MonsterInBattle has already been initialized.");
            return;
        }
        this.starLevel = starLevel;
        this.isAlly = isAlly;
        health = DefaultHealth;
        attack = DefaultAttack;
        defense = DefaultDefense;
        speed = DefaultSpeed;
        energy = 0;
        maxEnergy = setting.maxEnergy;
        skill_1_cooldown = 0;
        skill_2_cooldown = 0;
        ultimate_skill_cooldown = 0;
        isAlive = true;
        isInited = true;
    }
    public void StartActionTurn()
    {
        energy = Mathf.Min(energy + 1, maxEnergy);
        if(skill_1_cooldown > 0) skill_1_cooldown--;
        if(skill_2_cooldown > 0) skill_2_cooldown--;
        if(ultimate_skill_cooldown > 0) ultimate_skill_cooldown--;
    }
    public void UpdateHealthBar()
    {
        infoPanel?.UpdateHealthBar();
    }
    public void UpdateEnergyBar()
    {
        infoPanel?.UpdateEnergyBar();
    }
    public void UpdateBuffs()
    {
        infoPanel?.UpdateBuffs();
    }
    public virtual bool CanUseSkill_1()
    {
        return skill_1_cooldown == 0 ;
    }
    public virtual bool CanUseSkill_2()
    {
        return skill_2_cooldown == 0 ;
    }
    public virtual bool CanUseUltimateSkill()
    {
        return ultimate_skill_cooldown == 0;
    }
    public virtual void ApplySkill_1(Monster target)
    {
        Debug.Log($"<color=red>--{Name}-- 对 --{target.Name}-- 使用了 --{setting.skill_1.Name}--!</color>");
        skill_1_cooldown = setting.skill_1.cooldown;
    }
    public virtual void ApplySkill_2(Monster target)
    {
        Debug.Log($"<color=red>--{Name}-- 对 --{target.Name}-- 使用了 --{setting.skill_2.Name}--!</color>");
        skill_2_cooldown = setting.skill_2.cooldown;
    }
    public virtual void ApplyUltimateSkill(Monster target)
    {
        Debug.Log($"<color=red>--{Name}-- 对 --{target.Name}-- 使用了 --{setting.ultimate_skill.Name}--!</color>");
        ultimate_skill_cooldown = setting.ultimate_skill.cooldown;
    }
    public SkillTargetType GetSkillTargetType(int skillIndex)
    {
        switch(skillIndex)
        {
            case 1:
                return setting.skill_1.targetType;
            case 2:
                return setting.skill_2.targetType;
            case 3:
                return setting.ultimate_skill.targetType;
            default:
                Debug.LogError($"Invalid skill index {skillIndex} for monster {Name}");
                return SkillTargetType.Self; // Default fallback
        }
    }
    public void ApplySkill(int skillId, Monster target)
    {
        switch(skillId)
        {
            case 1:
                ApplySkill_1(target);
                break;
            case 2:
                ApplySkill_2(target);
                break;
            case 3:
                ApplyUltimateSkill(target);
                break;
            default:
                Debug.LogError($"Invalid skill index {skillId} for monster {Name}");
                break;
        }
    }
    public void RegisterInfoPanel(MonsterInfoPanel panel)
    {
        infoPanel = panel;
    }
    public void TakeDamege(int damage)
    {
        if(!isAlive)
        {
            Debug.LogWarning($"Monster {Name} is already dead. Cannot take more damage.");
            return;
        }
        health -= damage;
        if(health <= 0)
        {
            health = 0;
            isAlive = false;
            Debug.Log($"<color=red>Monster {Name} has died.</color>");
        }
        infoPanel?.UpdateHealthBar();
    }
    public void Heal(int amount)
    {
        if(!isAlive)
        {
            Debug.LogWarning($"Monster {Name} is dead. Cannot heal.");
            return;
        }
        health += amount;
        if(health > DefaultHealth)
        {
            health = DefaultHealth;
        }
        infoPanel?.UpdateHealthBar();
    }
    #endregion
}
