using System;
using UnityEngine;

public sealed class EquipmentGrowthSettings : SingletonSO<EquipmentGrowthSettings>
{
    [Serializable]
    public struct FlatBonus
    {
        public int initial;
        public int perLevel;
        public int At(int level) => initial + perLevel * level;
    }

    [Serializable]
    public struct PercentBonus
    {
        [Tooltip("0.05 表示 5%")]
        [Min(0)] public float initial;
        [Tooltip("0.01 表示每级增加 1 个百分点")]
        [Min(0)] public float perLevel;
        public float At(int level) => initial + perLevel * level;
    }

    [Serializable]
    public struct HelmetGrowth
    {
        public FlatBonus maxHealthBonus;
        public PercentBonus maxHealthBonusPercentage;
        public PercentBonus anticipationBonusPercentage;
    }

    [Serializable]
    public struct ArmorGrowth
    {
        public FlatBonus defenseBonus;
        public PercentBonus defenseBonusPercentage;
        public PercentBonus antiCriticalDamageMultiplierPercentage;
    }

    [Serializable]
    public struct BootsGrowth
    {
        public FlatBonus speedBonus;
        public FlatBonus attackBonus;
        public FlatBonus healthBonus;
    }

    [Serializable]
    public struct WeaponGrowth
    {
        public FlatBonus attackBonus;
        public PercentBonus attackBonusPercentage;
        public PercentBonus criticalChanceBonusPercentage;
    }

    [Serializable]
    public struct AccessoryGrowth
    {
        public FlatBonus defenseBonus;
        public FlatBonus attackBonus;
        public PercentBonus criticalChanceBonusPercentage;
    }

    [Serializable]
    public sealed class QualityGrowth<T> where T : struct
    {
        public T common;
        public T uncommon;
        public T rare;
        public T epic;
        public T legendary;

        public T Get(EquipmentQuality quality)
        {
            switch (quality)
            {
                case EquipmentQuality.Common: return common;
                case EquipmentQuality.Uncommon: return uncommon;
                case EquipmentQuality.Rare: return rare;
                case EquipmentQuality.Epic: return epic;
                case EquipmentQuality.Legendary: return legendary;
                default: throw new ArgumentOutOfRangeException(nameof(quality));
            }
        }
    }

    public QualityGrowth<HelmetGrowth> helmet = new QualityGrowth<HelmetGrowth>();
    public QualityGrowth<ArmorGrowth> armor = new QualityGrowth<ArmorGrowth>();
    public QualityGrowth<BootsGrowth> boots = new QualityGrowth<BootsGrowth>();
    public QualityGrowth<WeaponGrowth> weapon = new QualityGrowth<WeaponGrowth>();
    public QualityGrowth<AccessoryGrowth> accessory = new QualityGrowth<AccessoryGrowth>();
}
