using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MonsterInfoPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text monsterNameText;
    [SerializeField] private Image HealthFill;
    [SerializeField] private Image targetIcon;
    [SerializeField] private Transform EnergyContainer;
    [SerializeField] private Transform buffContainer;
    [SerializeField] private Sprite spriteEnergyFull;
    [SerializeField] private Sprite spriteEnergyEmpty;
    private Monster monster = null;
    private SimpleObjectPool EnergyIconPool = null;
    private SimpleObjectPool buffIconPool = null;
    public void SetMonster(Monster monster)
    {
        monster.RegisterInfoPanel(this);
        this.monster = monster;
        monsterNameText.text = monster.Name;
        UpdateHealthBar();
        UpdateEnergyBar();
        UpdateBuffs();
    }
    public void UpdateHealthBar()
    {
        HealthFill.fillAmount = (float)monster.Health / monster.DefaultHealth;
    }
    public async void UpdateEnergyBar()
    {
        if(EnergyIconPool == null)
        {
            EnergyIconPool = await PoolManager.Instance.GetPool("EnergyIcon");
        }
        while (EnergyContainer.childCount > 0)
        {
            EnergyIconPool.ReturnObject(EnergyContainer.GetChild(0).gameObject);
        }
        for(int i = 0; i < monster.MaxEnergy; i++)
        {
            GameObject EnergyIconObj = EnergyIconPool.GetObject();
            EnergyIconObj.transform.SetParent(EnergyContainer, false);
            Image EnergyImage = EnergyIconObj.GetComponent<Image>();
            if(EnergyImage == null)
            {
                EnergyImage = EnergyIconObj.AddComponent<Image>();
            }
            EnergyImage.sprite = (i < monster.Energy) ? spriteEnergyFull : spriteEnergyEmpty;
        }
    }
    public async void UpdateBuffs()
    {
        if (buffIconPool == null)
        {
            buffIconPool = await PoolManager.Instance.GetPool("BuffIcon");
        }
        // ReturnObject reparents the icon, shifting the remaining child indices.
        for (int i = buffContainer.childCount - 1; i >= 0; i--)
        {
            buffIconPool.ReturnObject(buffContainer.GetChild(i).gameObject);
        }
        foreach (var buff in BuffManager.Instance.GetBuffHandler(monster).GetAllBuffs())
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
