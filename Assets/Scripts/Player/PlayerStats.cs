using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Stats/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [Header("기본 스탯")]
    public int baseHealth;
    public int baseAttackPower;
    public int baseStackLimit;
    public float baseMoveSpeed;
    public float baseCritChance;
    public float baseDefense;       

    [Header("최종 스탯")]
    public int totalHealth;         //체력
    public int totalAttackPower;    //공격력
    public int totalStackLimit;     //스택 최대량
    public float totalMoveSpeed;    //이동 속도
    public float totalCritChance;   //치명타
    public float totalDefense;      //방어력

    public float attackMultiplier = 1f;
    public float moveSpeedMultiplier = 1f;

    public void ApplyItemStats(List<ItemData> items)
    {
        // 기본값 초기화
        totalHealth = baseHealth;
        totalAttackPower = baseAttackPower;
        totalMoveSpeed = baseMoveSpeed;
        totalStackLimit = baseStackLimit;
        totalCritChance = baseCritChance;
        totalDefense = baseDefense;

        

        // 아이템 스탯 누적
        foreach (var item in items)
        {
            if(item.stat == null) continue;

            totalHealth      += Mathf.RoundToInt(item.stat.increaseHealth);
            totalStackLimit  += Mathf.RoundToInt(item.stat.increaseStack);   
            totalCritChance  += item.stat.critChance;
            totalDefense     += item.stat.defense;
            //totalAttackPower += Mathf.RoundToInt(item.stat.attackPower);
            //totalMoveSpeed   += item.stat.attackSpeed;

            // 지수 증가 → 공격력은 누적 배율 적용
            attackMultiplier    *= (1f + item.stat.attackPower);
            moveSpeedMultiplier *= (1f + item.stat.moveSpeed);
        }


        // 지수 증가 계산 적용 (ex. 20% → *1.2)
        totalAttackPower = Mathf.RoundToInt(baseAttackPower * attackMultiplier);
        totalMoveSpeed = baseMoveSpeed * moveSpeedMultiplier;

        // 체력/스택 UI 적용
        int diff = totalHealth - PlayerUIManager.instace.playerHP.maxHealth;
        if (diff > 0)
            PlayerUIManager.instace.playerHP.IncreaseMaxHealth(diff);
        else if(diff < 0)
            PlayerUIManager.instace.playerHP.DecreaseMaxHealth(-diff);

        PlayerUIManager.instace.stackHP.maxStackHP = totalStackLimit;
    }
}
