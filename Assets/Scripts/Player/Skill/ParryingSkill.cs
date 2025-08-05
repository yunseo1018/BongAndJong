using Microsoft.Win32.SafeHandles;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ParryingSkill : MonoBehaviour
{
    [Header("# 패링")]
    Collider2D coll;
    public LayerMask targetLayer;
    public float range;
    public bool isParryingSuccess;

    [Header("# 패링 이펙트")]
    ParticleSystem effect;

    RaycastHit2D[] raycast;

    private void Awake()
    {
        coll = GetComponentsInChildren<Collider2D>()[1];
        effect = GetComponentInChildren<ParticleSystem>(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyAttack"))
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
                case "Enemy_1":
                    MeleeEnemyAI meleeLogic = ray.collider.GetComponent<MeleeEnemyAI>();
                    meleeLogic.ApplyKnockback(myPos);
                    break;
                case "Enemy_2":
                    RangeEnemyAI rangeLogic = ray.collider.GetComponent<RangeEnemyAI>();
                    rangeLogic.ApplyKnockback(myPos);
                    break;
            }
            Debug.Log(ray.collider.tag);
        }

        effect.gameObject.SetActive(true);
        effect.Play();
        effect.GetComponent<AudioSource>().Play();

        //#. 스택 추가
        PlayerManager.instace.stackHP.Paring();
    }

    // 무적 초기화
    IEnumerator PayyingReset()
    {
        yield return new WaitForSeconds(1f);
        isParryingSuccess = false;
    }
}
