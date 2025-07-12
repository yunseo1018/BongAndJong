using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Stats/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [Header("체력")]
    public int baseHealth;
    public int totalHealth;        //체력

    [Header("공격력")]
    public int baseAttackPower;
    public int totalAttackPower;    //공격력

    [Header("스택")]
    public int baseStackLimit;
    public int totalStackLimit;      //스택 최대량

    [Header("이동속도")]
    public float baseMoveSpeed;
    public float totalMoveSpeed;    //이동 속도

    [Header("치명타")]
    public float baseCritChance;
    public float totalCritChance;

    [Header("방어력")]
    public float baseDefense;
    public float totalDefense;

    public void ApplyItemStats(List<ItemData> items)
    {
        // 초기화
        totalHealth = baseHealth;
        totalAttackPower = baseAttackPower;
        totalMoveSpeed = baseMoveSpeed;
        totalStackLimit = baseStackLimit;
        totalCritChance = baseCritChance;
        totalDefense = baseDefense;

        float attackMultiplier = 1f;

        // 아이템 스탯 누적
        foreach (var item in items)
        {
            if(item.stat == null) continue;

            totalHealth      += Mathf.RoundToInt(item.stat.increaseHealth);
            totalStackLimit  += Mathf.RoundToInt(item.stat.increaseStack);   
            //totalAttackPower += Mathf.RoundToInt(item.stat.attackPower);
            totalCritChance  += item.stat.critChance;
            totalMoveSpeed   += item.stat.attackSpeed;
            totalDefense     += item.stat.defense;

            // 지수 증가 → 공격력은 누적 배율 적용
            attackMultiplier *= (1f + item.stat.attackPower);
        }


        // 지수 증가 계산 적용 (ex. 20% → *1.2)
        totalAttackPower = Mathf.RoundToInt(baseAttackPower * attackMultiplier);

        // UI 적용
        PlayerUIManager.instace.playerHP.IncreaseMaxHealth(totalHealth - PlayerUIManager.instace.playerHP.currentHealth);
        PlayerUIManager.instace.stackHP.maxStackHP = totalStackLimit;
    }
}
