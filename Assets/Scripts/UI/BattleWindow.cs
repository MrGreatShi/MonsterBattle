using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleWindow : WindowBase
{
    public override string windowName => "BattleWindow";
    private BattleSession battleSession => BattleSession.Instance;
    [SerializeField] private Button Btn_Skill_1;
    [SerializeField] private Button Btn_Skill_2;
    [SerializeField] private Button Btn_Ultimate_Skill;
    private int currentSkillIndex;
    protected override void OnCreate()
    {
        base.OnCreate();
        if(battleSession == null)
        {
            Debug.LogError("BattleSession not found in the scene.");
        }
    }
    protected override void OnShow(object args)
    {
        if(args is string monsterName)
        {
            Debug.Log($"[BattleWindow] Showing BattleWindow for monster: {monsterName}");
        }
        else
        {
            Debug.LogWarning("[BattleWindow] Show called without a valid monster name.");
        }
        Btn_Skill_1.onClick.AddListener(OnSkill_1ButtonClicked);
        Btn_Skill_2.onClick.AddListener(OnSkill_2ButtonClicked);
        Btn_Ultimate_Skill.onClick.AddListener(OnUltimateSkillButtonClicked);
        currentSkillIndex = 1; // Default to Skill 1
        Monster monsterInAction = battleSession.MonsterInAction;
        Btn_Skill_1.interactable = false;
        Btn_Skill_2.interactable = monsterInAction.CanUseSkill_2();
        Btn_Ultimate_Skill.interactable = monsterInAction.CanUseUltimateSkill();
        battleSession.UpdateMonsterTarget(1);
    }
    protected override void OnHide()
    {
        base.OnHide();
        Btn_Skill_1.onClick.RemoveListener(OnSkill_1ButtonClicked);
        Btn_Skill_2.onClick.RemoveListener(OnSkill_2ButtonClicked);
        Btn_Ultimate_Skill.onClick.RemoveListener(OnUltimateSkillButtonClicked);
    }
    public void UpdateSkillIcon()
    {
        Monster monster = battleSession.MonsterInAction;
    }
    private void OnSkill_1ButtonClicked()
    {
        if(battleSession == null)
        {
            Debug.LogWarning("BattleSession is null. Cannot handle skill button click.");
            return;
        }
        if(currentSkillIndex == 2) Btn_Skill_2.interactable = true;
        else if(currentSkillIndex == 3) Btn_Ultimate_Skill.interactable = true;
        currentSkillIndex = 1;
        battleSession.UpdateMonsterTarget(1);
        Btn_Skill_1.interactable = false;
    }
    private void OnSkill_2ButtonClicked()
    {
        if(battleSession == null)
        {
            Debug.LogWarning("BattleSession is null. Cannot handle skill button click.");
            return;
        }
        if(currentSkillIndex == 1) Btn_Skill_1.interactable = true;
        else if(currentSkillIndex == 3) Btn_Ultimate_Skill.interactable = true;
        currentSkillIndex = 2;
        battleSession.UpdateMonsterTarget(2);
        Btn_Skill_2.interactable = false;
    }
    private void OnUltimateSkillButtonClicked()
    {
        if(battleSession == null)
        {
            Debug.LogWarning("BattleSession is null. Cannot handle skill button click.");
            return;
        }
        if(currentSkillIndex == 1) Btn_Skill_1.interactable = true;
        else if(currentSkillIndex == 2) Btn_Skill_2.interactable = true;
        currentSkillIndex = 3;
        battleSession.UpdateMonsterTarget(3);
        Btn_Ultimate_Skill.interactable = false;
    }
}
