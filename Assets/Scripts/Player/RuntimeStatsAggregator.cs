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
        if (runtime == null) runtime = Instantiate(template);

        // 1) 상점 업그레이드 -> 베이스 세팅
        ApplyShopBase();

        // 2) 아이템 모디파이어 누적 (가감/배율)
        var items = playerInventory != null ? playerInventory.items : null;
        ApplyItemModifiers(items);

        // 3) 시너지 보너스 적용 (인벤토리에서 규칙 계산)
        ApplySynergyBonuses();

        // 4) 실제 시스템에 반영 (HP/스택 등)
        ApplyToSystems();
    }

    // ================= Internals =================

    // 상점 레벨을 기반으로 베이스 스탯 갱신
    void ApplyShopBase()
    {
        // 기본 능력치(상점 증가치) - 템플릿값이 아니라 shop 값을 사용
        runtime.health = shop.baseHealth + shop.healthIncrement[shop.healthLevel - 1];
        runtime.stackLimit = shop.baseStack + shop.stackIncrement[shop.stackLevel - 1];
        runtime.attackPower = Mathf.RoundToInt(shop.baseAttack * Mathf.Pow(1f + shop.attackIncrement, shop.attackLevel - 1));
        runtime.moveSpeed = shop.baseSpeed * Mathf.Pow(1f + shop.speedIncrement, shop.speedLevel - 1);

        // 템플릿에서 가져오는 기본치(상점에서 관리 안 하는 항목)
        runtime.attackSpeed = template.attackSpeed;
        runtime.critChance = template.critChance;
        runtime.defense = template.defense;
        runtime.parryingRange = template.parryingRange;
        runtime.parryingDamage = template.parryingDamage; // 여기선 “기본값 또는 배율 저장용”으로 사용
        runtime.knockbackPower = template.knockbackPower;
        runtime.synergyDamage = template.synergyDamage;  // 스킬 데미지 배율 저장용
        runtime.coolTime = template.coolTime;       // 쿨감 배율 저장용(이후 아이템/시너지로 수정)
    }

    // 아이템 가산/배율 누적
    void ApplyItemModifiers(List<ItemData> items)
    {
        if (items == null) return;

        // 배율
        float atkMul = 1f, moveMul = 1f, aspdMul = 1f, cdMul = 1f, skillMul = 1f;
        float parryRangeMul = 1f, parryDmgMul = 1f;

        // 가산
        int hpAdd = 0, stackAdd = 0;
        float defAdd = 0f, critAdd = 0f, knockAdd = 0f;

        foreach (var it in items)
        {
            if (it == null || it.stat == null) continue;
            var s = it.stat;

            // Flat
            hpAdd += s.increaseHealth;
            stackAdd += s.increaseStack;
            defAdd += s.defense;
            knockAdd += s.knockbackPower;

            // Mul (0 ~ 1 범위라 가정. 필요시 Clamp)
            atkMul *= (1f + s.attackDamage);
            moveMul *= (1f + s.moveSpeed);
            aspdMul *= (1f + s.attackSpeed);
            cdMul *= (1f - Mathf.Clamp01(s.coolTime));       // ★ 감소율 누적
            skillMul *= (1f + s.synergyDamage);
            parryRangeMul *= (1f + s.paryyingRange);                 // 패링 범위
            parryDmgMul *= (1f + s.paryyingDamage);                //   패링 데미지

            // Crit: 퍼센트포인트 누적 (0 ~ 1)
            critAdd += s.critChance;
        }

        // 반영
        runtime.health += hpAdd;
        runtime.stackLimit += stackAdd;
        runtime.defense += defAdd;
        runtime.knockbackPower += knockAdd;
        runtime.critChance = Mathf.Clamp01(runtime.critChance + critAdd);
        runtime.attackPower = Mathf.RoundToInt(runtime.attackPower * atkMul);

        // Mul 반영
        runtime.moveSpeed = Mathf.Max(0.01f, runtime.moveSpeed * moveMul);
        runtime.attackSpeed = Mathf.Max(0.01f, runtime.attackSpeed * aspdMul);

        // 배율 계열 일괄 반영
        runtime.synergyDamage *= skillMul;                       // 스킬 데미지 배율
        runtime.parryingRange *= parryRangeMul;                  // 패링 범위 배율
        runtime.parryingDamage *= parryDmgMul;                    // 패링 데미지 배율
        runtime.coolTime = Mathf.Max(cooldownMin, cdMul);  // 쿨다운 배율(최소 바닥)

        // 공격속도(애니/시스템 쪽에서 해석)
        // 필요 시 runtime에 attackSpeedMul 필드를 추가해 넘기세요.
        // 예: runtime.attackSpeedMul = aspdMul;
    }

    // 인벤토리 기준 시너지 효과 적용
    void ApplySynergyBonuses()
    {
        if (playerInventory == null) return;

        var syn = playerInventory.CalculateSynergyBonuses();

        // 물리 공격력 배율
        runtime.attackPower = Mathf.RoundToInt(runtime.attackPower * syn.physAtkMul);

        // 체력 배율
        runtime.health = Mathf.RoundToInt(runtime.health * syn.hpMul);

        // 치확 가산
        runtime.critChance = Mathf.Clamp01(runtime.critChance + syn.critAdd);

        // 스킬/패링 배율 (시스템에서 이 값들을 곱해 사용)
        runtime.synergyDamage *= syn.skillDmgMul;
        runtime.parryingDamage *= syn.parryDmgMul;
    }

    // 실제 게임 시스템에 값 반영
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


        // 이동속도/공격력 등은 각 시스템에서 runtime 값을 참조하도록 연결해두세요.
        // 예) player.movementSpeed = runtime.moveSpeed;
        //     combat.attackPower   = runtime.attackPower;
        //     skillSystem.cooldownMul = runtime.coolTime;
        //     skillSystem.skillDmgMul = runtime.synergyDamage;
        //     parrySystem.damageMul   = runtime.parryingDamage;
    }
}

