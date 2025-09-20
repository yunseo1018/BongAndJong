using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Stats/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [Header("기본 스탯")]
    public int baseHealth;
    public int baseStackLimit;
    public int baseAttackPower;
    public float baseMoveSpeed;
    public float baseCritChance;   // 0~1
    public float baseDefense;

    [Header("최종 스탯")]
    public int totalHealth;         // 체력
    public int totalStackLimit;     // 스택 최대량
    public int totalAttackPower;    // 공격력
    public float totalMoveSpeed;      // 이동 속도
    public float totalCritChance;     // 0~1
    public float totalDefense;        // 방어력

    // 파생 파라미터(다른 시스템에서 사용)
    public float totalAttackSpeedMul = 1f;   // 애니/공속 배율
    public float totalCooldownMul = 1f;   // 스킬 쿨타임 배율 (작을수록 빠름)
    public float totalKnockbackAdd = 0f;   // 넉백 가산
    public float totalSynergyDmgMul = 1f;   // 시너지 데미지 배율

    // 내부 누적용
    float attackMultiplier;
    float moveSpeedMultiplier;
    float attackSpeedMultiplier;
    float cooldownMultiplier;

    public void ApplyItemStats(List<ItemData> items)
    {
        // 1) 기본값 초기화
        totalHealth = baseHealth;
        totalAttackPower = baseAttackPower;     // 임시 초기값
        totalMoveSpeed = baseMoveSpeed;
        totalStackLimit = baseStackLimit;
        totalCritChance = baseCritChance;      // 0~1 가정
        totalDefense = baseDefense;

        // 2) 배율은 "로컬 변수"로 (매 호출 리셋)
        float atkMul = 1f;
        float mvMul = 1f;
        float aspdMul = 1f;
        float cdMul = 1f;
        float syMul = 1f;

        int hpAdd = 0;
        int stackAdd = 0;
        float defAdd = 0f;
        float critAdd = 0f;
        float knockAdd = 0f;

        // 3) 아이템 누적
        if (items != null)
        {
            foreach (var item in items)
            {
                if (item == null || item.stat == null) continue;
                var s = item.stat;

                // Flat
                hpAdd += s.increaseHealth;
                stackAdd += s.increaseStack;
                defAdd += s.defense;
                knockAdd += s.knockbackPower;

                // Percent (0~1 가정; 필요시 Clamp)
                float ad = Mathf.Clamp(s.attackDamage, -0.9f, 10f);
                float ms = Mathf.Clamp(s.moveSpeed, -0.9f, 10f);
                float asv = Mathf.Clamp(s.attackSpeed, -0.9f, 10f);
                float cd = Mathf.Clamp01(s.coolTime);          // 0~1
                float sy = Mathf.Max(-0.9f, s.synergyDamage);  // -90%~+

                atkMul *= (1f + ad);
                mvMul *= (1f + ms);
                aspdMul *= (1f + asv);
                cdMul *= (1f - cd);          // 쿨감은 감소라 (1-감소율)
                syMul *= (1f + sy);

                // 치확은 퍼센트포인트 합산으로 가정
                critAdd += s.critChance;      // 0~1 합산
            }
        }

        // 4) 합산 반영
        totalHealth += hpAdd;
        totalStackLimit += stackAdd;
        totalDefense += defAdd;
        totalCritChance = Mathf.Clamp01(totalCritChance + critAdd);

        // 5) 최종 계산 + 포화 변환(오버플로우 방지)
        totalMoveSpeed = Mathf.Max(0.01f, baseMoveSpeed * mvMul);

        // 공격력은 음수 금지, int 상한 포화
        double atkCalc = (double)baseAttackPower * (double)atkMul;
        if (atkCalc < 0) atkCalc = 0;
        if (atkCalc > int.MaxValue) atkCalc = int.MaxValue;
        totalAttackPower = (int)Math.Round(atkCalc);

        // 파생 파라미터
        totalAttackSpeedMul = aspdMul;
        const float COOLDOWN_MIN = 0.6f;        // 최소 40%까지만 단축
        totalCooldownMul = Mathf.Max(COOLDOWN_MIN, cdMul);

        // HP/스택 시스템 반영 (인벤토리 변경 시에만 이 함수 호출!)
        var hpComp = PlayerManager.instace.playerHP;
        int diff = totalHealth - hpComp.maxHealth;
        if (diff > 0) hpComp.IncreaseMaxHealth(diff);
        else if (diff < 0) hpComp.DecreaseMaxHealth(-diff);

        PlayerManager.instace.stackHP.maxStackHP = totalStackLimit;
    }

}
