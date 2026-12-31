using UnityEngine;

public class Boots : Equipment
{
    public override EquipmentType equipmentType { get; protected set; } = EquipmentType.Boots;
    private EquipmentGrowthSettings.BootsGrowth Growth =>
        EquipmentGrowthSettings.Instance.boots.Get(equipmentQuality);

    public int speedBonus => Growth.speedBonus.At(level);
    public int attackBonus => Growth.attackBonus.At(level);
    public int healthBonus => Growth.healthBonus.At(level);

    public void AttachToMonster(Monster monster)
    {
        monster.ModifyAttribute("speed", speedBonus);
        monster.ModifyAttribute("attack", attackBonus);
        monster.ModifyAttribute("health", healthBonus);
    }

    public void DetachFromMonster(Monster monster)
    {
        monster.ModifyAttribute("speed", -speedBonus);
        monster.ModifyAttribute("attack", -attackBonus);
        monster.ModifyAttribute("health", -healthBonus);
    }
}
