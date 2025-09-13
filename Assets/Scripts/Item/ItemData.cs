using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SynergyType { 신수, 불, 물, 바람, 철갑, 고대의힘, 뇌전, 무구, 법보, 부적, 사천왕 }
public enum ItemTier { 일반, 희귀, 전설, 고대 }

[System.Serializable]
public class ItemStat
{
    public float attackPower; //공격력
    public float critChance;  //치명타
    public float attackSpeed; //공격속도
    public float moveSpeed;   //이동속도
    public float skillDamage; //스킬데미지
    public float coolTime;    //쿨타임 감소
    public float increaseHealth; //체력 증가 
    public float defense;     //방어력
    public float increaseStack; //스택 증가
}

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item")]
public class ItemData : ScriptableObject
{
    public string itmeId;
    public string itemName;
    public Sprite icon;
    [TextArea] public string description;
    [TextArea] public string effect;
    //public ItemTier tier;
    public int price;

    public List<SynergyType> synergyTypes;
    public ItemStat stat;
}
