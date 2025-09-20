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
    private float tatalDamage;
    public PlayerStats playerStats;

    [Header("# 패링")]
    public LayerMask targetLayer;
    public float range;
    public bool isParryingSuccess;

    [Header("# 패링 이펙트")]
    ParticleSystem effect;

    RaycastHit2D[] raycast;

    private void Awake()
    {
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

    void ParryingSuccess()
    {
        isParryingSuccess = true;
        raycast = Physics2D.CircleCastAll(transform.position, range, Vector2.zero, 0, targetLayer);

        Vector2 myPos = transform.position;

        //#. 데미지 적용 및, 넉백 
        foreach(RaycastHit2D ray in raycast)
        {
            switch(ray.collider.tag)
            {
                case "MeleeEnemy":
                    MeleeEnemyAI meleeLogic = ray.collider.GetComponent<MeleeEnemyAI>();
                    meleeLogic.ApplyKnockback(myPos);
                    MeleeEnemyHP meleeHP = ray.collider.GetComponent<MeleeEnemyHP>();

                    tatalDamage = Random.Range(minDamage, maxDamage);
                    meleeHP.TakeDamge((int)tatalDamage);
                    break;
                case "RangeEnemy":
                    RangeEnemyAI rangeLogic = ray.collider.GetComponent<RangeEnemyAI>();
                    rangeLogic.ApplyKnockback(myPos);
                    RangeEnemyHP RangeHP = ray.collider.GetComponent<RangeEnemyHP>();

                    tatalDamage = Random.Range(minDamage, maxDamage);
                    RangeHP.TakeDamge((int)tatalDamage);
                    break;
                case "BigEnemy":
                    //RangeEnemyAI rangeLogic = ray.collider.GetComponent<RangeEnemyAI>();
                    //rangeLogic.ApplyKnockback(myPos);
                    BigEnemyHP bigHP = ray.collider.GetComponent<BigEnemyHP>();

                    tatalDamage = Random.Range(minDamage, maxDamage);
                    bigHP.TakeDamge((int)tatalDamage);
                    break;
            }
        }

        //#. 패링 이펙트
        effect.gameObject.SetActive(true);
        effect.Play();
        effect.GetComponent<AudioSource>().Play();

        //#. 스택 추가
        PlayerManager.instace.stackHP.Paring();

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
}
