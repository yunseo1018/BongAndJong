using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopStatUpgrade : MonoBehaviour
{
    [Header("# Scripts")]
    public PlayerStats playerStats;
    public PlayerInventory playerInventory;
    public UpgradeProgression progression;

    [Header("# 레벨업 설정")]
    public int maxLevel = 5;
    public int baseHealth = 100;
    public int baseAttack = 10;
    public int baseStack = 100;
    public float baseSpeed = 5f;

    [Header("# 레벨업 증가값")]
    public int healthIncrement = 10;
    public float attackIncrement = 0.05f;  // 5%
    public int stackIncrement = 10;
    public float speedIncrement = 0.02f;

    [Header("# 현재 업그레이드 레벨")]
    [Range(1, 5)] public int healthLevel = 1;
    [Range(1, 5)] public int attackLevel = 1;
    [Range(1, 5)] public int speedLevel = 1;
    [Range(1, 5)] public int stackLevel = 1;

    [Header("소지한 골드")]
    public int totalGold = 0;

    void Start()
    {
        ApplyAllStats();
    }

    void Update()
    {
        totalGold = PlayerManager.instace.totalGold;
    }

    // 공통 함수 초기화
    public void ApplyAllStats()
    {
        var inv = playerInventory.items;

        // 상점 업그레이드 기반 스탯 계산
        playerStats.baseHealth = baseHealth + healthIncrement * (healthLevel - 1);
        playerStats.baseStackLimit = baseStack + stackIncrement * (stackLevel - 1);
        playerStats.baseAttackPower = Mathf.RoundToInt(baseAttack * Mathf.Pow(1f + attackIncrement, attackLevel - 1));
        playerStats.baseMoveSpeed = baseSpeed * Mathf.Pow(1f + speedIncrement, speedLevel - 1);

        // 아이템 기반 합산
        playerStats.ApplyItemStats(inv);
    }

    // 체력 증가
    public void UpgradeHealth()
    {
        if (healthLevel > maxLevel) return;
        int cost = progression.healthCostPerLevel[healthLevel - 1];
        if (totalGold < cost)
        {
            Debug.Log("돈이 모자름..");
            return;
        }
        PlayerManager.instace.totalGold -= cost;
        healthLevel++;

        ApplyAllStats();
    }

    // 공격력 증가
    public void UpgradeAttack()
    {
        if (attackLevel > maxLevel) return;
        int cost = progression.attackCostPerLevel[attackLevel - 1];
        if (totalGold < cost)
        {
            Debug.Log("돈이 모자름..");
            return;
        }
        PlayerManager.instace.totalGold -= cost;
        attackLevel++;

        ApplyAllStats();
    }

    // 스택량 증가
    public void UpgradeStack()
    {
        if (stackLevel > maxLevel) return;
        int cost = progression.stackCostPerLevel[stackLevel - 1];
        if (totalGold < cost)
        {
            Debug.Log("돈이 모자름..");
            return;
        }
        PlayerManager.instace.totalGold -= cost;
        stackLevel++;

        ApplyAllStats();
    }

    // 스피드 증가
    public void UpgradeSpeed()
    {
        if (speedLevel > maxLevel) return;
        int cost = progression.speedCostPerLevel[speedLevel - 1];
        if (totalGold < cost)
        {
            Debug.Log("돈이 모자름..");
            return;
        }
        PlayerManager.instace.totalGold -= cost;
        speedLevel++;

        ApplyAllStats();
    }
}
