using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StatMultipliers
{
    // 1 = 변화 없음
    public float attackPower = 1f;
    public float moveSpeed = 1f;
    public float attackSpeed = 1f;
    public float skillDamage = 1f;
    public float parryRange = 1f;
    public float parryDamage = 1f;
    public float cooldown = 1f; // 0.8f = 20% 단축
    public float goldPer = 1f;

    public void Reset()
    {
        attackPower = 1f;
        moveSpeed = 1f;
        attackSpeed = 1f;
        skillDamage = 1f;
        parryRange = 1f;
        parryDamage = 1f;
        cooldown = 1f;
        goldPer = 1f;
    }
}
