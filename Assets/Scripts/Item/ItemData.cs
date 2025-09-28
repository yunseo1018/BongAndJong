using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//public enum SynergyType { 신수, 불, 물, 바람, 철갑, 고대의힘, 뇌전, 무구, 법보, 부적, 사천왕 }
public enum SynergyType { 무구, 법보, 부적 }
public enum ItemTier { 일반, 희귀, 전설, 고대 }

[System.Serializable]
public class ItemStat
{
    [Range(0f, 1f)] public float attackDamage;    //공격력
    [Range(0f, 1f)] public float attackSpeed;    //공격 속도
    [Range(0f, 1f)] public float critChance;     //치명타
    [Range(0f, 1f)] public float moveSpeed;      //이동속도
    [Range(0f, 1f)] public float synergyDamage;  //시너지 데미지
    [Range(0f, 1f)] public float coolTime;       //쿨타임 감소
    [Range(0f, 1f)] public float defense;        //방어력
    [Range(0f, 1f)] public float paryyingRange;  //패링 범위
    [Range(0f, 1f)] public float paryyingDamage; //패링 데미지
    [Range(0f, 1f)] public float knockbackPower; //넉백 파워
    [Range(0f, 1f)] public float goldPer; //넉백 파워
    public int increaseHealth; //체력 증가 
    public int increaseStack;  //스택 증가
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
