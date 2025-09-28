using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackSkill : MonoBehaviour
{
    [Header("# Base Stats")]
    [SerializeField] private int baseDamage = 5;  // 기본 데미지

    [Header("# Critical")]
    [SerializeField] private float critMultiplier = 1.5f; // 치명타 배율

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var aggr = RuntimeStatsAggregator.instance;
        float atkMul = aggr?.stats.mul.attackPower ?? 1f;
        float critChance = aggr?.stats.add.crit ?? 0.05f;

        // 최종 데미지
        int finalDamage = Mathf.RoundToInt(baseDamage * atkMul);

        // 치명타 판정
        bool isCrit = Random.value < critChance;
        if (isCrit)
        {
            finalDamage = Mathf.RoundToInt(finalDamage * critMultiplier);
            // TODO: 치명타 이펙트, 사운드 넣을 수 있음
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
