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
    public int Health {
         get => health;
         protected set
        {
            health = Mathf.Clamp(value, 0, DefaultHealth);
            infoPanel?.UpdateHealthBar();
        }       
    }
    public int Attack { get; protected set; }
    public int Defense { get; protected set; }
    public int Speed { get; protected set; }
    private int energy;
    public int Energy {
        get => energy;
        set{
            energy = Mathf.Clamp(value, 0, MaxEnergy);
            infoPanel?.UpdateEnergyBar();
        }
    }
    public int MaxEnergy { get; protected set; }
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
        Health = DefaultHealth;
        Attack = DefaultAttack;
        Defense = DefaultDefense;
        Speed = DefaultSpeed;
        Energy = 0;
        MaxEnergy = setting.MaxEnergy;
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
    public void TakeDamege(int damage)
    {
        if(!isAlive)
        {
            Debug.LogWarning($"Monster {Name} is already dead. Cannot take more damage.");
            return;
        }
        Health -= damage;
        DetailWindow.Instance.ShowText(transform.position, damage, 1);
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
    public void Heal(int amount)
    {
        if(!isAlive)
        {
            Debug.LogWarning($"Monster {Name} is dead. Cannot heal.");
            return;
        }
        Health += amount;
        DetailWindow.Instance.ShowText(transform.position, amount, 3);
    }
    #endregion
}
