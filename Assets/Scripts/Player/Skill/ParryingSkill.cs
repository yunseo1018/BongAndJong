using Microsoft.Win32.SafeHandles;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ParryingSkill : MonoBehaviour
{
    [Header("# 스탯")]
    [SerializeField] private float minDamage = 8f;
    [SerializeField] private float maxDamage = 14f;
    
    public PlayerStats playerStats;

    [Header("# 패링")]
    public LayerMask targetLayer;
    public float range = 4f;
    public bool isParryingSuccess;
    private float finalRange = 0f;

    [Header("# 패링 이펙트")]
    ParticleSystem effect;

    RaycastHit2D[] raycast;

    private void Awake()
    {
        finalRange = range;
        effect = GetComponentInChildren<ParticleSystem>(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("EnemyAttack"))
        {
            //#. 적이 먼저 공격함
            MeleeEnemyHP melee = collision.gameObject.GetComponentInParent<MeleeEnemyHP>();
            if (melee != null && melee.isAttack) { return; }
            else
            {
                //#. 패링 성공
                ParryingSuccess();
                StartCoroutine(PayyingReset());
            }
        }
    }

    //#. 뇌목 아이템 있는지 확인
    bool HasItem(string id)
    {
        var inv = PlayerManager.instance?.playerInventory;
        if (inv?.items == null) return false;
        for (int i = 0; i < inv.items.Count; i++)
        {
            var it = inv.items[i];
            if (it != null && it.itmeId == id) return true;
        }
        return false;
    }

    void ParryingSuccess()
    {
        isParryingSuccess = true;
        raycast = Physics2D.CircleCastAll(transform.position, range, Vector2.zero, 0, targetLayer);

        // 집계기에서 배율 읽기 (없으면 1)
        var aggr = RuntimeStatsAggregator.instance;
        float rangeMul = aggr?.stats.mul.parryRange ?? 1f;
        float dmgMul = aggr?.stats.mul.parryDamage ?? 1f;

        // 최종 범위: 베이스 × 배율
        finalRange = range * rangeMul;

        // 범위 내 타겟 찾기 (CircleCastAll 대신 OverlapCircleAll이 더 적합)
        var hits = Physics2D.OverlapCircleAll(transform.position, finalRange, targetLayer);

        Vector2 myPos = transform.position;

        //#. 데미지 적용 및, 넉백 
        foreach (var hit in hits)
        {
            // 최종 데미지: 랜덤 베이스 × 배율(치명타 없음)
            int finalDamage = Mathf.RoundToInt(Random.Range(minDamage, maxDamage) * dmgMul);

            bool hasParryShock = HasItem("42");             // 아이템 42 여부
            switch (hit.tag)
            {
                case "MeleeEnemy":
                {
                    bool shock = hasParryShock && Random.value < 0.2f;
                    float stunSeconds = shock ? 2f : 0.7f;

                    MeleeEnemyAI meleeLogic = hit.GetComponent<MeleeEnemyAI>();
                    meleeLogic.ApplyKnockback(myPos, stunSeconds, shock);
                    MeleeEnemyHP meleeHP = hit.GetComponent<MeleeEnemyHP>();
                    meleeHP.TakeDamge(finalDamage);
                    break;
                }
                case "RangeEnemy":
                {
                    bool shock = hasParryShock && Random.value < 0.2f;
                    float stunSeconds = shock ? 2f : 0.7f;

                    RangeEnemyAI rangeLogic = hit.GetComponent<RangeEnemyAI>();
                    rangeLogic.ApplyKnockback(myPos, stunSeconds, shock);
                    RangeEnemyHP RangeHP = hit.GetComponent<RangeEnemyHP>();
                    RangeHP.TakeDamge(finalDamage);
                    break;
                    }
                case "BigEnemy":
                {
                    bool shock = hasParryShock && Random.value < 0.2f;
                    float stunSeconds = shock ? 2f : 0f;

                    BigEnemyAI bigLogic = hit.GetComponent<BigEnemyAI>();
                    bigLogic.ApplyKnockback(stunSeconds, shock);
                    BigEnemyHP bigHP = hit.GetComponent<BigEnemyHP>();
                    bigHP.TakeDamge(finalDamage);
                    break;
                }
                case "BossEnemy":
                    BossEnemyHP bossHp = hit.GetComponent<BossEnemyHP>();
                    bossHp.TakeDamge(finalDamage);
                    break;
            }
        }

        //#. 패링 이펙트
        effect.gameObject.SetActive(true);
        effect.Play();
        effect.GetComponent<AudioSource>().Play();

        //#. 스택 추가
        PlayerManager.instance.stackHP.Parrying();

        // 패링 범위 안에 있는 갯수만큼 스택 포인트 추가
        //for (int i = 0; i < raycast.Length; i++)
        //{
        //    PlayerManager.instace.stackHP.Paring();
        //}
    }

    // 무적 초기화
    IEnumerator PayyingReset()
    {
        yield return new WaitForSeconds(0.5f);
        isParryingSuccess = false;
    }

    // 디버그: 에디터에서 베이스 범위 확인 (런타임 배율은 반영 안됨)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, finalRange);
    }
}
