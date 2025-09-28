using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RuntimeStats
{
    public StatMultipliers mul = new StatMultipliers();
    public StatAdditives add = new StatAdditives();

    // ---------- 선택적: 최종치 헬퍼 ----------
    // 원하는 곳에서만 사용. 안 쓰면 무시해도 됨.

    public int FinalAttack(int baseAtk) => Mathf.RoundToInt(baseAtk * mul.attackPower);
    public float FinalMoveSpeed(float baseMove) => Mathf.Max(0.01f, baseMove * mul.moveSpeed);
    public float FinalAttackSpeed(float baseAspd) => Mathf.Max(0.01f, baseAspd * mul.attackSpeed);
    public int FinalSkillDamage(int baseDmg) => Mathf.RoundToInt(baseDmg * mul.skillDamage);
    public float FinalCooldown(float baseCd) => baseCd * mul.cooldown;
    public float FinalParryRange(float baseRange) => baseRange * mul.parryRange;
    public int FinalParryDamage(int baseMin, int baseMax)
        => Mathf.RoundToInt(Random.Range(baseMin, baseMax) * mul.parryDamage);

    public int FinalMaxHP(int baseHP) => baseHP + add.health;        // hp 배율을 쓰려면 외부에서 곱해도 됨
    public int FinalStack(int baseStack) => baseStack + add.stack;
    public float FinalCrit(float baseCrit) => Mathf.Clamp01(baseCrit + add.crit);
    public float FinalDefense(float baseDef) => baseDef + add.defense;
    public float FinalKnockback(float baseKnock) => baseKnock + add.knockback;
}

public class RuntimeStatsAggregator : MonoBehaviour
{
    public static RuntimeStatsAggregator instance;

    [Header("# 참조")]
    public PlayerInventory playerInventory;   // 아이템
    public ShopStatUpgrade shop;              // 상점(배율/가산 헬퍼)

    [Header("# 결과: 배율 + 가산")]
    public RuntimeStats stats = new RuntimeStats();

    [Header("# 쿨타임 최소 배율(바닥)")]
    [Range(0.3f, 1f)] public float cooldownMin = 0.6f;


    void Awake() 
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void RecalculateAll()
    {
        stats.mul.Reset();
        stats.add.Reset();

        ApplyShop();     // 상점 효과 반영(배율/가산)
        ApplyItems();    // 아이템 효과 반영(배율/가산)
        ApplySynergy();  // 시너지 효과 반영(배율/가산 필요 시)
    }

    // 상점
    void ApplyShop()
    {
        // 배율(×)
        stats.mul.attackPower *= shop.GetAttackMulFromLevels(shop.attackLevel); 
        stats.mul.moveSpeed *= shop.GetSpeedMulFromLevels(shop.speedLevel);

        // 가산(+)
        stats.add.health += shop.GetHealthAddFromLevels(shop.healthLevel);
        stats.add.stack += shop.GetStackAddFromLevels(shop.stackLevel);

        // 상점이 공속/쿨감/스킬뎀/방어/치확 등을 주면 여기에 추가
        // stats.mul.attackSpeed *= ...
        // stats.mul.cooldown = Mathf.Max(cooldownMin, stats.mul.cooldown * (1f - 감소율));
        // stats.add.defense += ...
        // stats.add.crit    += ...
    }

    // 아이템
    void ApplyItems()
    {
        var items = playerInventory != null ? playerInventory.items : null;
        if (items == null) return;

        foreach (var it in items)
        {
            if (it?.stat == null) continue;
            var s = it.stat;

            // 배율(X)
            stats.mul.attackPower *= (1f + s.attackDamage);
            stats.mul.moveSpeed *= (1f + s.moveSpeed);
            stats.mul.attackSpeed *= (1f + s.attackSpeed);
            stats.mul.skillDamage *= (1f + s.synergyDamage);
            stats.mul.parryRange *= (1f + s.paryyingRange);
            stats.mul.parryDamage *= (1f + s.paryyingDamage);
            stats.mul.cooldown = Mathf.Max(cooldownMin, stats.mul.cooldown * (1f - Mathf.Clamp01(s.coolTime)));
            stats.mul.goldPer *= (1f + Mathf.Clamp(s.goldPer, 0f, 10f));

            // 가산(+)
            stats.add.health += s.increaseHealth;
            stats.add.stack += s.increaseStack;
            stats.add.defense += s.defense;
            stats.add.crit = Mathf.Clamp01(stats.add.crit + s.critChance);
            stats.add.knockback += s.knockbackPower;
        }
    }

    // 시너지
    void ApplySynergy()
    {
        if (playerInventory == null) return;
        var syn = playerInventory.CalculateSynergyBonuses();

        // 배율(X)
        stats.mul.attackPower *= syn.physAtkMul;
        stats.mul.skillDamage *= syn.skillDmgMul;
        stats.mul.parryDamage *= syn.parryDmgMul;

        // 가산(+) — 규칙 있으면 추가
        // stats.add.crit += syn.critAdd; // (시너지가 치확을 퍼센트포인트로 준다면)
        // HP 배율을 쓰고 싶다면, 최종 적용 시점에 (baseHP + add.health) * hpMul 형태로 처리 권장
    }

}
