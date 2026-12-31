using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public abstract class Monster : MonoBehaviour
{
    [Header("基础属性")]
    [SerializeField] protected MonsterSetting setting;
    public string Name => setting.monsterName;
    public Sprite Icon => setting.monsterIcon;
    protected int starLevel;
    public int StarLevel => starLevel;
    public int DefaultHealth => setting.attributes[starLevel].Health;
    public int DefaultAttack => setting.attributes[starLevel].Attack;
    public int DefaultDefense => setting.attributes[starLevel].Defense;
    public int DefaultSpeed => setting.Speed;
    private Skill runtimeSkill1;
    private Skill runtimeSkill2;
    private Skill runtimeSkillUltimate;
    public Skill Skill_1 => runtimeSkill1 ?? setting.skill_1;
    public Skill Skill_2 => runtimeSkill2 ?? setting.skill_2;
    public Skill Skill_Ultimate => runtimeSkillUltimate ?? setting.skill_Ultimate;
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
    private int health;
    public int Health
    {
        get => health;
        protected set
        {
            health = Mathf.Clamp(value, 0, MaxHealth);
            infoPanel?.UpdateHealthBar();
        }
    }
    private Attribute maxHealth;
    private Attribute attack;
    private Attribute defense;
    private Attribute speed;
    public int MaxHealth => maxHealth.Value;
    public int Attack => attack.Value;
    public int Defense => defense.Value;
    public int Speed => speed.Value;
    private int energy;
    public int Energy {
        get => energy;
        set{
            energy = Mathf.Clamp(value, 0, MaxEnergy);
            infoPanel?.UpdateEnergyBar();
        }
    }
    public int MaxEnergy { get; protected set; }
    public float criticalChance;
    public float antiCriticalChance;
    public float criticalDamageMultiplier;
    public float antiCriticalDamageMultiplier;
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
        maxHealth = new Attribute(DefaultHealth);
        attack = new Attribute(DefaultAttack);
        defense = new Attribute(DefaultDefense);
        speed = new Attribute(DefaultSpeed);
        health = MaxHealth;
        Energy = 0;
        MaxEnergy = setting.MaxEnergy;
        criticalChance = setting.criticalChance;
        antiCriticalChance = setting.antiCriticalChance;
        criticalDamageMultiplier = setting.criticalDamageMultiplier;
        antiCriticalDamageMultiplier = setting.antiCriticalDamageMultiplier;
        runtimeSkill1 = setting.skill_1.CreateRuntimeCopy();
        runtimeSkill2 = setting.skill_2.CreateRuntimeCopy();
        runtimeSkillUltimate = setting.skill_Ultimate.CreateRuntimeCopy();
        Skill_1.Reset();
        Skill_2.Reset();
        Skill_Ultimate.Reset();
        isAlive = true;
        isInited = true;
    }
    public void RegisterInfoPanel(MonsterInfoPanel panel)
    {
        infoPanel = panel;
    }
    public void StartActionTurn()
    {
        Energy = Mathf.Min(Energy + 1, MaxEnergy);
        Skill_1.UpdateCooldown();
        Skill_2.UpdateCooldown();
        Skill_Ultimate.UpdateCooldown();
    }
    public void UpdateBuffs()
    {
        infoPanel?.UpdateBuffs();
    }
    public SkillTargetType GetSkillTargetType(int skillIndex)
    {
        switch(skillIndex)
        {
            case 0:
                return SkillTargetType.None; // Default fallback
            case 1:
                return setting.skill_1.targetType;
            case 2:
                return setting.skill_2.targetType;
            case 3:
                return setting.skill_Ultimate.targetType;
            default:
                Debug.LogError($"Invalid skill index {skillIndex} for monster {Name}");
                return SkillTargetType.Self; // Default fallback
        }
    }
    public virtual async UniTask Apply(int skillId, Monster target)
    {
        if(skillId == 1)
        {
            await ApplySkill_1(target);
            return ;
        }
        if(skillId == 2)
        {
            await ApplySkill_2(target);
            return;
        }
        if(skillId == 3)
        {
            await ApplyUltimateSkill(target);
            return;
        }     
    }
    public virtual bool CanApplySkill_1()
    {
        return Skill_1.IsAvailable && Energy >= Skill_1.energyCost;
    }
    public virtual bool CanApplySkill_2()
    {
        return Skill_2.IsAvailable && Energy >= Skill_2.energyCost;
    }
    public virtual bool CanApplyUltimateSkill()
    {
        return Skill_Ultimate.IsAvailable && Energy >= Skill_Ultimate   .energyCost;
    }
    public async virtual UniTask ApplySkill_1(Monster target)
    {
        Skill_1.Claim();
        Energy -= Skill_1.energyCost;
    }
    public async virtual UniTask ApplySkill_2(Monster target)
    {
        Skill_2.Claim();
        Energy -= Skill_2.energyCost;
    }
    public async virtual UniTask ApplyUltimateSkill(Monster target)
    {
        Skill_Ultimate.Claim();
        Energy -= Skill_Ultimate.energyCost;
    }
    public virtual void TakeDamege(
        int damage, 
        Monster source, 
        DamageType damageType = DamageType.Direct)
    {
        if(!isAlive)
        {
            Debug.LogWarning($"Monster {Name} is already dead. Cannot take more damage.");
            return;
        }
        int finalDamage = damage;
        finalDamage = Mathf.Max(finalDamage - Defense, 1);
        int damageTextType = 1; // Normal damage text type
        if(damageType == DamageType.Direct && Random.GetRandomBool(source.criticalChance - antiCriticalChance))
        {
            float critMultiplier = Mathf.Max(source.criticalDamageMultiplier - antiCriticalDamageMultiplier, 1.0f);
            finalDamage = Mathf.RoundToInt(damage * critMultiplier);
            damageTextType = 2; // Critical damage text type
        }
        Health -= finalDamage;
        DetailWindow.Instance.ShowText(transform.position, finalDamage, damageTextType);
        if(Health <= 0)
        {
            Health = 0;
            HandleDeath();
        }
    }
    private void HandleDeath()
    {
        isAlive = false;
        BattleSession.Instance.HandleMonsterDeath(this);
        Debug.Log($"<color=red>Monster {Name} has died.</color>");
        infoPanel?.gameObject.SetActive(false);
        gameObject.SetActive(false);
        
    }
    public void Heal(int amount, Monster source, bool canCritical)
    {
        if(!isAlive)
        {
            Debug.LogWarning($"Monster {Name} is dead. Cannot heal.");
            return;
        }
        int healTextType = 3;
        if (canCritical && Random.GetRandomBool(source.criticalChance))
        {
            amount = Mathf.CeilToInt(amount * source.criticalDamageMultiplier) ;
            healTextType = 4;
        }
        Health += amount;
        DetailWindow.Instance.ShowText(transform.position, amount, healTextType);
    }
    public void ModifyAttribute(string attributeName, int additionalValue = 0, float multiplier = 1.0f)
    {
        switch(attributeName.ToLower())
        {
            case "health":
                int lastMaxHealth = maxHealth.Value;
                maxHealth.additionalValue += additionalValue;
                maxHealth.multiplier *= multiplier;
                if(maxHealth.Value > lastMaxHealth)  // 最大血量增长，血量同步提升
                {
                    Health += (maxHealth.Value - lastMaxHealth);
                }
                else if(maxHealth.Value < lastMaxHealth) // 最大血量下降，血量不能超过最大血量
                {
                    Health = Mathf.Min(Health, MaxHealth);
                }               
                break;
            case "attack":
                attack.additionalValue += additionalValue;
                attack.multiplier *= multiplier;
                break;
            case "defense":
                defense.additionalValue += additionalValue;
                defense.multiplier *= multiplier;
                break;
            case "speed":
                speed.additionalValue += additionalValue;
                speed.multiplier *= multiplier;
                break;
            case "criticalchance":
                criticalChance += multiplier;
                break;
            case "anticriticalchance":
                antiCriticalChance += multiplier;
                break;
            case "criticaldamage":
                criticalDamageMultiplier += multiplier;
                break;
            case "anticriticaldamage":
                antiCriticalDamageMultiplier += multiplier;
                break;
            default:
                Debug.LogError($"Unknown attribute name: {attributeName}");
                break;
        }
    }
    public void ModifyAttribute(string attributeName, float multiplier)
        => ModifyAttribute(attributeName, 0, multiplier);
    #endregion
}

public struct Attribute
{
    public int defaultValue;
    public int additionalValue;
    public float multiplier;
    public int Value => Mathf.RoundToInt((defaultValue + additionalValue) * multiplier);
    public Attribute(int defaultValue)
    {
        this.defaultValue = defaultValue;
        additionalValue = 0;
        multiplier = 1.0f;
    }
}
public enum DamageType
{
    Direct,
    Indirect,
    Real,
}
public enum DamageCriticalType
{
    Normal,
    Critical
}