using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MonsterInfoPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text monsterNameText;
    [SerializeField] private Image healthFill;
    [SerializeField] private Image targetIcon;
    [SerializeField] private Transform energyContainer;
    [SerializeField] private Transform buffContainer;
    [SerializeField] private Sprite spriteEnergyFull;
    [SerializeField] private Sprite spriteEnergyEmpty;
    private Monster monster = null;
    private BuffHandler buffHandler = null;
    private SimpleObjectPool energyIconPool = null;
    private SimpleObjectPool buffIconPool = null;
    public void SetMonster(Monster monster)
    {
        monster.RegisterInfoPanel(this);
        this.monster = monster;
        monsterNameText.text = monster.Name;
        UpdateHealthBar();
        UpdateEnergyBar();
        buffHandler = BuffManager.Instance.GetBuffHandler(monster);
    }
    public void UpdateHealthBar()
    {
        healthFill.fillAmount = (float)monster.health / monster.DefaultHealth;
    }
    public async void UpdateEnergyBar()
    {
        if(energyIconPool == null)
        {
            energyIconPool = await PoolManager.Instance.GetPool("EnergyIcon");
        }
        foreach(Transform child in energyContainer)
        {
            energyIconPool.ReturnObject(child.gameObject);
        }
        for(int i = 0; i < monster.maxEnergy; i++)
        {
            GameObject energyIconObj = energyIconPool.GetObject();
            energyIconObj.transform.SetParent(energyContainer, false);
            Image energyImage = energyIconObj.GetComponent<Image>();
            if(energyImage == null)
            {
                energyImage = energyIconObj.AddComponent<Image>();
            }
            energyImage.sprite = (i < monster.energy) ? spriteEnergyFull : spriteEnergyEmpty;
        }
    }
    public async void UpdateBuffs()
    {
        if (buffIconPool == null)
        {
            buffIconPool = await PoolManager.Instance.GetPool("BuffIcon");
        }
        foreach (Transform child in buffContainer)
        {
            buffIconPool.ReturnObject(child.gameObject);
        }
        foreach (var buff in buffHandler.GetAllBuffs())
        {
            GameObject buffIconObj = buffIconPool.GetObject();
            buffIconObj.transform.SetParent(buffContainer, false);
            var buffIcon = buffIconObj.GetComponent<BuffIcon>();
            if (buffIcon == null)
            {
                buffIcon = buffIconObj.AddComponent<BuffIcon>();
            }
            buffIcon.SetBuff(buff);
        }
    }
    public void SetAsTarget(bool canBeTarget)
    {
        targetIcon.gameObject.SetActive(canBeTarget);
    }
    public void OnTargetClicked()
    {
        if (monster != null)
        {
            Debug.Log($"Target clicked for monster: {monster.Name}");
            BattleSession battleSession = FindObjectOfType<BattleSession>();
            if (battleSession != null)
            {
                battleSession.ConfirmTarget(monster);
            }
            else
            {
                Debug.LogWarning("BattleSession not found in the scene.");
            }
        }
    }
}
