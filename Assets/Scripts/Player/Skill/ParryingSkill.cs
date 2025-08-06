using Microsoft.Win32.SafeHandles;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ParryingSkill : MonoBehaviour
{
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
        if (collision.CompareTag("EnemyAttack") )
        {
            ParryingSuccess();
            StartCoroutine(PayyingReset());
        }
    }

    void ParryingSuccess()
    {
        isParryingSuccess = true;
        raycast = Physics2D.CircleCastAll(transform.position, range, Vector2.zero, 0, targetLayer);

        Vector2 myPos = transform.position;

        foreach(RaycastHit2D ray in raycast)
        {
            switch(ray.collider.tag)
            {
                case "Enemy":
                    MeleeEnemyAI meleeLogic = ray.collider.GetComponent<MeleeEnemyAI>();
                    meleeLogic.ApplyKnockback(myPos);
                    break;
                case "Enemy_2":
                    RangeEnemyAI rangeLogic = ray.collider.GetComponent<RangeEnemyAI>();
                    rangeLogic.ApplyKnockback(myPos);
                    break;
            }
        }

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
        yield return new WaitForSeconds(1f);
        isParryingSuccess = false;
    }
}
