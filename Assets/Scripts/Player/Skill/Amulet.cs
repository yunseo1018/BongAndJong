using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Amulet : MonoBehaviour
{
    [HideInInspector] public PlayerPooler playerPooler;

    [Header("# 오브젝트 참조")]
    public float minDamage = 15;
    public float maxDamage = 30;
    public float shotSpeed = 5f;
    public float stayTime = 8f;

    float tatalDamage;
    float dir = 1;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        rb.velocity = Vector2.zero;
        Invoke(nameof(ReturnSelf), stayTime);
    }

    void Start()
    {
        playerPooler = GetComponentInParent<PlayerPooler>(true);
    }

    void OnDisable()
    {
        CancelInvoke();
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(dir * shotSpeed, rb.velocity.y);
    }

    public void Fire(Transform playerDir)
    {
        dir = playerDir.transform.localScale.x;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        switch(collision.tag)
        {
            case "MeleeEnmey":
                MeleeEnemyAI meleeLogic = collision.GetComponent<MeleeEnemyAI>();
                meleeLogic.ApplyKnockback(transform.position);
                MeleeEnemyHP meleeHP = collision.GetComponent<MeleeEnemyHP>();

                tatalDamage = Random.Range(minDamage, maxDamage);
                meleeHP.TakeDamge((int)tatalDamage);

                playerPooler.ReturnAmulet(gameObject);
                break;
            case "RangeEnemy":
                RangeEnemyAI rangeLogic = collision.GetComponent<RangeEnemyAI>();
                rangeLogic.ApplyKnockback(transform.position);
                RangeEnemyHP RangeHP = collision.GetComponent<RangeEnemyHP>();

                tatalDamage = Random.Range(minDamage, maxDamage);
                RangeHP.TakeDamge((int)tatalDamage);

                playerPooler.ReturnAmulet(gameObject);
                break;
            case "BigEnemy":
                BigEnemyHP bigHP = collision.GetComponent<BigEnemyHP>();

                tatalDamage = Random.Range(minDamage, maxDamage);
                bigHP.TakeDamge((int)tatalDamage);

                playerPooler.ReturnAmulet(gameObject);
                break;
            case "BossEnemy":
                playerPooler.ReturnAmulet(gameObject);
                break;
        }

    }

    void ReturnSelf()
    {
        playerPooler.ReturnAmulet(gameObject);
    }
}
