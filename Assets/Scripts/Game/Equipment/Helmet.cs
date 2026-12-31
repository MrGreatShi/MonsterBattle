using UnityEngine;

public class Helmet : Equipment
{
    public override EquipmentType equipmentType { get; protected set; } = EquipmentType.Helmet;
    private EquipmentGrowthSettings.HelmetGrowth Growth =>
        EquipmentGrowthSettings.Instance.helmet.Get(equipmentQuality);

    public int maxHealthBonus => Growth.maxHealthBonus.At(level);
    public float maxHealthBonusPercentage => Growth.maxHealthBonusPercentage.At(level);
    public float anticipationBonusPercentage => Growth.anticipationBonusPercentage.At(level);

    public void AttachToMonster(Monster monster)
    {
        monster.ModifyAttribute("health", maxHealthBonus, 1f + maxHealthBonusPercentage);
        monster.ModifyAttribute("anticriticalchance", anticipationBonusPercentage);
    }

    public void DetachFromMonster(Monster monster)
    {
        monster.ModifyAttribute("health", -maxHealthBonus, 1f / (1f + maxHealthBonusPercentage));
        monster.ModifyAttribute("anticriticalchance", -anticipationBonusPercentage);
    }
}
