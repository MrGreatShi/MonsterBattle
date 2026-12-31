using UnityEngine;

public class Weapon : Equipment
{
    public override EquipmentType equipmentType { get; protected set; } = EquipmentType.Weapon;
    private EquipmentGrowthSettings.WeaponGrowth Growth =>
        EquipmentGrowthSettings.Instance.weapon.Get(equipmentQuality);

    public int attackBonus => Growth.attackBonus.At(level);
    public float attackBonusPercentage => Growth.attackBonusPercentage.At(level);
    public float criticalChanceBonusPercentage => Growth.criticalChanceBonusPercentage.At(level);

    public void AttachToMonster(Monster monster)
    {
        monster.ModifyAttribute("attack", attackBonus, 1f + attackBonusPercentage);
        monster.ModifyAttribute("criticalchance", criticalChanceBonusPercentage);
    }

    public void DetachFromMonster(Monster monster)
    {
        monster.ModifyAttribute("attack", -attackBonus, 1f / (1f + attackBonusPercentage));
        monster.ModifyAttribute("criticalchance", -criticalChanceBonusPercentage);
    }
}
