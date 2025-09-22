using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Stats/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [Header("# 기본 스탯(템플릿)")]
    public int health       = 100;//체력
    public int stackLimit   = 100;//스택량
    public int attackPower  = 10; //공격력
    public float moveSpeed  = 5f; //이동 속도
    public float critChance = 0f; //치명타
    public float defense    = 0f; //방어력

    [Header("# 특수 스탯(옵션)")]
    public float parryingRange  = 0f; //패링 범위
    public float parryingDamage = 0f; //패링 데미지
    public float knockbackPower = 0f; //넉백 파워
    public float synergyDamage;  //시너지 데미지
    public float coolTime;       //쿨타임 감소

    public void ApplyItemStats(List<ItemData> items)
    {
        //#. 이 함수를 어떻게 대체할지 생각하고, 수정하기
    }
}
