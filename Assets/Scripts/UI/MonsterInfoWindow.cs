using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterInfoWindow : WindowBase
{
    public override string windowName => "MonsterInfoWindow";
    [SerializeField] private MonsterInfoPanel[] monsterInfoPanels;
    private BattleSession battleSession => BattleSession.Instance;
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
        base.OnShow(args);
        UpdatePanelPosition();
    }
    public void UpdatePanelPosition()
    {
        Camera mainCamera = Camera.main;
        for(int i = 0; i < battleSession.monstersCount; i++)
        {
            Monster monster = battleSession.GetMonsterAtIndex(i);
            Vector3 screenPosition = mainCamera.WorldToScreenPoint(monster.transform.position);
            Ray ray = mainCamera.ScreenPointToRay(screenPosition);
            if(screenPosition.z > 0f && Physics.Raycast(ray, out RaycastHit hit))
            {
                RectTransform panelRect = monsterInfoPanels[i].GetComponent<RectTransform>();
                RectTransform canvasRect = (RectTransform)panelRect.parent;
                Vector3 hitScreenPosition = mainCamera.WorldToScreenPoint(hit.point);
                if(RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect, (Vector2)hitScreenPosition, null, out Vector2 canvasPosition))
                {
                    Vector3 panelLocalPosition = panelRect.localPosition;
                    panelLocalPosition.x = canvasPosition.x;
                    panelLocalPosition.y = canvasPosition.y;
                    panelRect.localPosition = panelLocalPosition;
                    monsterInfoPanels[i].SetMonster(monster);
                    monsterInfoPanels[i].gameObject.SetActive(true);
                }
                else
                {
                    Debug.LogWarning($"Could not convert hit position for monster info panel {i}.");
                    monsterInfoPanels[i].gameObject.SetActive(false);
                }
            }
            else
            {
                Debug.LogWarning($"Could not find a valid position for monster info panel {i}.");
                monsterInfoPanels[i].gameObject.SetActive(false);
            }
        }
    }
    public void HideAllTargetIcons()
    {
        foreach(var panel in monsterInfoPanels)
        {
            panel.SetAsTarget(false);
        }
    }
    public void UpdateTargetIcons(Monster monsterInAction, SkillTargetType targetType)
    {
        for(int i = 0; i < battleSession.monstersCount; i++)
        {
            Monster monster = battleSession.GetMonsterAtIndex(i);
            if(!monster.IsAlive) continue;
            if(monster == monsterInAction && targetType == SkillTargetType.Self)
            {   
                monsterInfoPanels[i].SetAsTarget(true);
            } 
            else if(monsterInAction.IsHostile(monster) && targetType == SkillTargetType.Enemy)
            {
                monsterInfoPanels[i].SetAsTarget(true);
            }
            else if(!monsterInAction.IsHostile(monster) && targetType == SkillTargetType.Ally)
            {
                monsterInfoPanels[i].SetAsTarget(true);
            }
            else
            {
                monsterInfoPanels[i].SetAsTarget(false);
            }
        }
    }
}
