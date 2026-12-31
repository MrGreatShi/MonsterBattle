using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetailWindow : WindowBase
{
    public static DetailWindow Instance { get; private set; }
    public override string windowName => "DetailWindow";
    
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private int normalSize = 36;
    [SerializeField] private Color criticalColor = Color.yellow;
    [SerializeField] private int criticalSize = 48;
    [SerializeField] private Color normalHealColor = Color.green;
    [SerializeField] private int normalHealSize = 36;
    [SerializeField] private Color criticalHealColor = Color.green;
    [SerializeField] private int criticalHealSize = 36;
    private SimpleObjectPool damageTextPool;

    protected override void OnCreate()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }
    protected override async void OnShow(object args = null)
    {
        base.OnShow(args);
        damageTextPool = await PoolManager.Instance.GetPool("DamageText");
    }
    protected override void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public async void ShowText(Vector3 worldPosition, int damage, int damageType)
    {
        Camera worldCamera = Camera.main;
        if (worldCamera == null)
        {
            Debug.LogError("Cannot show damage text because the main camera was not found.");
            return;
        }

        Vector3 screenPosition = worldCamera.WorldToScreenPoint(worldPosition);
        if (screenPosition.z <= 0f)
        {
            return;
        }

        RectTransform windowRect = (RectTransform)transform;
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Cannot show damage text because DetailWindow is not under a Canvas.");
            return;
        }

        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                windowRect, (Vector2)screenPosition, uiCamera, out Vector2 localPosition))
        {
            Debug.LogError("Could not convert the damage position to DetailWindow coordinates.");
            return;
        }

        if (damageTextPool == null)
        {
            damageTextPool = await PoolManager.Instance.GetPool("DamageText");
        }
        if (damageTextPool == null)
        {
            Debug.LogError("Damage text pool could not be initialized.");
            return;
        }

        GameObject damageTextObj = damageTextPool.GetObject();
        damageTextObj.transform.SetParent(windowRect, false);

        DamageText damageText = damageTextObj.GetComponent<DamageText>();
        RectTransform damageTextRect = damageTextObj.GetComponent<RectTransform>();
        if (damageText != null && damageTextRect != null)
        {
            GetColorAndSize(damageType, out Color textColor, out int textSize);
            damageText.Initialize(
                new Vector3(localPosition.x + Random.Range(-80f, 80f), localPosition.y + 50, 0f),
                damage,
                textColor,
                textSize);
        }
        else
        {
            Debug.LogError("Pooled damage text must have DamageText and RectTransform components.");
            damageTextPool.ReturnObject(damageTextObj);
        }
    }
    private void GetColorAndSize(int damageType, out Color color, out int size)
    {
        switch (damageType)
        {
            case 1: // Normal damage
                color = normalColor;
                size = normalSize;
                break;
            case 2: // Critical damage
                color = criticalColor;
                size = criticalSize;
                break;
            case 3: // Heal
                color = normalHealColor;
                size = normalHealSize;
                break;
            case 4: // Critical heal
                color = criticalHealColor;
                size = criticalHealSize;
                break;
            default:
                Debug.LogWarning("Unknown damage type: " + damageType);
                color = normalColor;
                size = normalSize;
                break;
        }
    }
}
