using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackSkill : MonoBehaviour
{
    [Header("# Base Stats")]
    [SerializeField] private int baseDamage = 5;  // 기본 데미지

    [Header("# Critical")]
    [SerializeField] private float critMultiplier = 1.5f; // 치명타 배율

    // ★ 조건: 체력 30% 이하 + 인벤토리 아이템ID=26 보유 → +20% 데미지
    float GetLowHpBonusMul()
    {
        var pm = PlayerManager.instance;
        if (pm == null || pm.playerHP == null || pm.playerInventory == null)
            return 1f;

        // 체력 비율 체크
        int cur = pm.playerHP.currentHealth;
        int max = Mathf.Max(1, pm.playerHP.maxHealth);
        bool lowHP = (cur <= 0.3f * max);

        if (!lowHP) return 1f;

        // 인벤토리에서 아이템 ID=26 보유 여부 체크
        var items = pm.playerInventory.items;
        if (items == null) return 1f;

        for (int i = 0; i < items.Count; i++)
        {
            var it = items[i];
            if (it != null && it.itmeId == "26") // ★ 여기서 it.id가 26인지 확인
                return 1.2f;               // 20% 추가 데미지
        }

        return 1f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var aggr = RuntimeStatsAggregator.instance;
        float atkMul = aggr?.stats.mul.attackPower ?? 1f;
        float critChance = aggr?.stats.add.crit ?? 0.05f;

        // 쌍룡검
        float lowHpMul = GetLowHpBonusMul();

        // 기본 데미지 계산
        int finalDamage = Mathf.RoundToInt(baseDamage * atkMul * lowHpMul);

        // 퍼펙트 보너스: 부모의 PlayerSkill에서 이번 스윙에 퍼펙트가 활성인지 확인
        var pSkill = GetComponentInParent<PlayerSkill>();
        if (pSkill != null && pSkill.currentSwingPerfect)
        {
            finalDamage = Mathf.RoundToInt(finalDamage * pSkill.perfectBonusMul); // 기본 2배
        }

        // Gangta 시너지 확인
        var special = PlayerManager.instance.player.GetComponentInChildren<SpecialSkill>();
        if (special != null && special.isGangta)
        {
            finalDamage = Mathf.RoundToInt(finalDamage * 1.5f);
        }

        // 치명타 판정
        bool isCrit = Random.value < critChance;
        if (isCrit)
        {
            finalDamage = Mathf.RoundToInt(finalDamage * critMultiplier);
            // 치명타 이펙트, 사운드 등 처리 가능
        }

        //#. 에너미 데미지 적용
        switch (collision.tag)
        {
            case "MeleeEnemy":
                MeleeEnemyHP meleeHP = collision.GetComponent<MeleeEnemyHP>();
                meleeHP.TakeDamge(finalDamage);
                break;
            case "RangeEnemy":
                RangeEnemyHP RangeHP = collision.GetComponent<RangeEnemyHP>();
                RangeHP.TakeDamge(finalDamage);
                break;
            case "BigEnemy":
                BigEnemyHP bigEnemyHP = collision.GetComponent<BigEnemyHP>();
                bigEnemyHP.TakeDamge(finalDamage);
                break;
            case "BossEnemy":
                BossEnemyHP bossHp = collision.GetComponent<BossEnemyHP>();
                bossHp.TakeDamge(finalDamage);
                break;
        }
    }
}
