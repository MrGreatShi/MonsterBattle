using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleWindow : WindowBase
{
    public override string windowName => "BattleWindow";
    private BattleSession battleSession => BattleSession.Instance;
    [SerializeField] private Button Btn_Skill_1;
    [SerializeField] private Transform Btn_Skill_1_Mask;
    [SerializeField] private Button Btn_Skill_2;
    [SerializeField] private Transform Btn_Skill_2_Mask;
    [SerializeField] private Button Btn_Ultimate_Skill;
    [SerializeField] private Transform Btn_Ultimate_Skill_Mask;
    [SerializeField] private Transform actionSequenceFrame;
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
        Btn_Skill_1.onClick.AddListener(OnSkill_1ButtonClicked);
        Btn_Skill_2.onClick.AddListener(OnSkill_2ButtonClicked);
        Btn_Ultimate_Skill.onClick.AddListener(OnUltimateSkillButtonClicked);

        // 获取当前行动的怪物，更新技能按钮的图标和可用性        
        Monster monsterInAction = battleSession.MonsterInAction;
        Btn_Skill_1.GetComponent<Image>().sprite = monsterInAction.Skill_1.Icon;
        Btn_Skill_2.GetComponent<Image>().sprite = monsterInAction.Skill_2.Icon;
        Btn_Ultimate_Skill.GetComponent<Image>().sprite = monsterInAction.Skill_Ultimate.Icon;
        Btn_Skill_1_Mask.gameObject.SetActive(!monsterInAction.CanApplySkill_1());
        if (!monsterInAction.Skill_1.IsCdReady)
        {
            Btn_Skill_1_Mask.GetComponentInChildren<TextMeshProUGUI>().text = $"{monsterInAction.Skill_1.CurrentCooldown}";
        }
        Btn_Skill_2_Mask.gameObject.SetActive(!monsterInAction.CanApplySkill_2());
        if (!monsterInAction.Skill_2.IsCdReady)
        {
            Btn_Skill_2_Mask.GetComponentInChildren<TextMeshProUGUI>().text = $"{monsterInAction.Skill_2.CurrentCooldown}";
        }
        Btn_Ultimate_Skill_Mask.gameObject.SetActive(!monsterInAction.CanApplyUltimateSkill());
        if (!monsterInAction.Skill_Ultimate.IsCdReady)
        {
            Btn_Ultimate_Skill_Mask.GetComponentInChildren<TextMeshProUGUI>().text = $"{monsterInAction.Skill_Ultimate.CurrentCooldown}";
        }
        Btn_Skill_1.interactable = monsterInAction.CanApplySkill_1();
        Btn_Skill_2.interactable = monsterInAction.CanApplySkill_2();
        Btn_Ultimate_Skill.interactable = monsterInAction.CanApplyUltimateSkill();
        
        // 开始默认不选择技能
        currentSkillIndex = 0;
        battleSession.UpdateMonsterTarget(0);
    }
    protected override void OnHide()
    {
        base.OnHide();
        Btn_Skill_1.onClick.RemoveListener(OnSkill_1ButtonClicked);
        Btn_Skill_2.onClick.RemoveListener(OnSkill_2ButtonClicked);
        Btn_Ultimate_Skill.onClick.RemoveListener(OnUltimateSkillButtonClicked);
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
    public void UpdateActionSequence(List<Monster> monsterSequence)
    {
        int count = monsterSequence.Count;
        for(int i = 0; i < actionSequenceFrame.childCount; i++)
        {
            if(i < count)
            {
                actionSequenceFrame.GetChild(i).gameObject.SetActive(true);
                actionSequenceFrame.GetChild(i).GetComponent<Image>().sprite = monsterSequence[i].Icon;
            }
            else
            {
                actionSequenceFrame.GetChild(i).gameObject.SetActive(false);
            }
        }       
    }
}
