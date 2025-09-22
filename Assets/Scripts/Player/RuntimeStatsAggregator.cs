using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RuntimeStatsAggregator : MonoBehaviour
{
    [Header("# 참조")]
    public PlayerStats template;         
    public PlayerInventory playerInventory;
    public ShopStatUpgrade shop;
    public PlayerHP playerHP;
    public StackManager stackManager;


    // 런타임에서 사용하는 최종 스탯
    public PlayerStats runtime;

    [Header("쿨타임 최소 배율")]
    [Range(0.3f, 1f)] public float cooldownMin = 0.6f;

    void Awake()
    {
        // 템플릿을 복제해서 런타임 전용 인스턴스 생성
        runtime = Instantiate(template);
    }

    public void RecalculateAll()
    {
        if (runtime == null) return;

        // 1) 상점 업그레이드 적용 (ShopStatUpgrade 레벨 기반)
        ApplyShopBase();

        // 2) 아이템 효과 누적
        var items = playerInventory != null ? playerInventory.items : null;
        ApplyItemModifiers(items);

        // 3) HP/스택 등 시스템에 반영
        ApplyToSystems();
    }

    void ApplyShopBase()
    {
        runtime.health = shop.baseHealth + shop.healthIncrement * (shop.healthLevel - 1);
        runtime.stackLimit = shop.baseStack + shop.stackIncrement * (shop.stackLevel - 1);
        runtime.attackPower = Mathf.RoundToInt(shop.baseAttack * Mathf.Pow(1f + shop.attackIncrement, shop.attackLevel - 1));
        runtime.moveSpeed = shop.baseSpeed * Mathf.Pow(1f + shop.speedIncrement, shop.speedLevel - 1);

        runtime.critChance = template.critChance;
        runtime.defense = template.defense;
        runtime.parryingRange = template.parryingRange;
        runtime.parryingDamage = template.parryingDamage;
        runtime.knockbackPower = template.knockbackPower;
        runtime.synergyDamage = template.synergyDamage;
        runtime.coolTime = template.coolTime;
    }

    void ApplyItemModifiers(List<ItemData> items)
    {
        if (items == null) return;

        float atkMul = 1f;
        float moveMul = 1f;
        float aspdMul = 1f;
        float cdMul = 1f;
        float synMul = 1f;

        int hpAdd = 0;
        int stackAdd = 0;
        float defAdd = 0f;
        float critAdd = 0f;
        float knockAdd = 0f;

        foreach (var it in items)
        {
            if (it == null || it.stat == null) continue;
            var s = it.stat;

            hpAdd += s.increaseHealth;
            stackAdd += s.increaseStack;
            defAdd += s.defense;
            knockAdd += s.knockbackPower;

            atkMul *= (1f + s.attackDamage);
            moveMul *= (1f + s.moveSpeed);
            aspdMul *= (1f + s.attackSpeed);
            cdMul *= (1f - s.coolTime);
            synMul *= (1f + s.synergyDamage);

            critAdd += s.critChance;
        }

        runtime.health += hpAdd;
        runtime.stackLimit += stackAdd;
        runtime.defense += defAdd;
        runtime.knockbackPower += knockAdd;
        runtime.critChance = Mathf.Clamp01(runtime.critChance + critAdd);

        runtime.attackPower = Mathf.RoundToInt(runtime.attackPower * atkMul);
        runtime.moveSpeed = Mathf.Max(0.01f, runtime.moveSpeed * moveMul);

        // 파생 스탯
        runtime.synergyDamage = synMul;
        runtime.coolTime = Mathf.Max(cooldownMin, cdMul);
    }

    void ApplyToSystems()
    {
        if (playerHP != null)
        {
            int diff = runtime.health - playerHP.maxHealth;
            if (diff > 0) playerHP.IncreaseMaxHealth(diff);
            else if (diff < 0) playerHP.DecreaseMaxHealth(-diff);
        }

        if (stackManager != null)
        {
            stackManager.maxStackHP = runtime.stackLimit;
        }
    }
}

