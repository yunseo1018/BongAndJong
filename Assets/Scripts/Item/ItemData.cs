using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SynergyType { 신수, 불, 물, 바람, 철갑, 고대의힘, 뇌전, 무구, 법보, 부적, 사천왕 }
public enum ItemTier { 일반, 희귀, 전설, 고대 }

[System.Serializable]
public class ItemStat
{
    public float attackPower;
    public float critChance;
    public float attackSpeed;
    public float skillDamage;
}

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item")]
public class ItemData : ScriptableObject
{
    public string itmeId;
    public string itemName;
    public Sprite icon;
    public string description;
    public string effect;
    public ItemTier tier;
    public int price;

    public List<SynergyType> synergyTypes;
    public ItemStat stat;
}
