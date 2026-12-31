using UnityEngine;

public class Armor : Equipment
{
    public override EquipmentType equipmentType { get; protected set; } = EquipmentType.Armor;
    private EquipmentGrowthSettings.ArmorGrowth Growth =>
        EquipmentGrowthSettings.Instance.armor.Get(equipmentQuality);

    public int defenseBonus => Growth.defenseBonus.At(level);
    public float defenseBonusPercentage => Growth.defenseBonusPercentage.At(level);
    public float antiCriticalDamageMultiplierPercentage => Growth.antiCriticalDamageMultiplierPercentage.At(level);

    public void AttachToMonster(Monster monster)
    {
        monster.ModifyAttribute("defense", defenseBonus, 1f + defenseBonusPercentage);
        monster.ModifyAttribute("anticriticaldamage", antiCriticalDamageMultiplierPercentage);
    }

    public void DetachFromMonster(Monster monster)
    {
        monster.ModifyAttribute("defense", -defenseBonus, 1f / (1f + defenseBonusPercentage));
        monster.ModifyAttribute("anticriticaldamage", -antiCriticalDamageMultiplierPercentage);
    }
}
