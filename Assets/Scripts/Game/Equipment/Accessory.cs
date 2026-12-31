using UnityEngine;

public class Accessory : Equipment
{
    public override EquipmentType equipmentType { get; protected set; } = EquipmentType.Accessory;
    private EquipmentGrowthSettings.AccessoryGrowth Growth =>
        EquipmentGrowthSettings.Instance.accessory.Get(equipmentQuality);

    public int defenseBonus => Growth.defenseBonus.At(level);
    public int attackBonus => Growth.attackBonus.At(level);
    public float criticalChanceBonusPercentage => Growth.criticalChanceBonusPercentage.At(level);

    public void AttachToMonster(Monster monster)
    {
        monster.ModifyAttribute("defense", defenseBonus);
        monster.ModifyAttribute("attack", attackBonus);
        monster.ModifyAttribute("criticalchance", criticalChanceBonusPercentage);
    }

    public void DetachFromMonster(Monster monster)
    {
        monster.ModifyAttribute("defense", -defenseBonus);
        monster.ModifyAttribute("attack", -attackBonus);
        monster.ModifyAttribute("criticalchance", -criticalChanceBonusPercentage);
    }
}
