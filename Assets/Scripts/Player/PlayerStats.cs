using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Stats/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [Header("기본 스탯")]
    public int health = 100;        //체력
    public int attackPower = 10;    //공격력
    public int stackLimit = 100;      //스택 최대량
    public float moveSpeed = 5f;    //이동 속도

}
