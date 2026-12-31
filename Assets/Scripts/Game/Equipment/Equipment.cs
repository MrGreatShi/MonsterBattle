using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EquipmentSet
{
    None,   //判断套装效果使用，未佩戴装备
    Mix,    //判断套装效果使用，佩戴了不同套装的装备
    Set1,
    Set2,
    Set3
}
public abstract class Equipment : ScriptableObject
{   
    public abstract EquipmentType equipmentType {get; protected set;} 
    public EquipmentSet equipmentSet;
    public EquipmentQuality equipmentQuality;
    public string equipmentName;
    public Sprite equipmentIcon;
    [SerializeField, Range(0, 20)] protected int level;
    public int Level => level;
    protected Monster owner;
}
public enum EquipmentType
{
    Helmet,
    Armor,
    Boots,
    Weapon,   
    Accessory
}
public enum EquipmentQuality
{
    Common = 0,
    Uncommon = 1,
    Rare = 2,
    Epic = 3,
    Legendary = 4
}
