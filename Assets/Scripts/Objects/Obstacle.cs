using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public int minDamage = 5;
    public int maxDamage = 13;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //#. 플레이어
        if (collision.CompareTag("Player"))
        {
            PlayerTakeDamage(collision);
        }

        //#. 근접 에너미
        if (collision.CompareTag("MeleeEnemy"))
        {
            MeleeTakeDamage(collision);
        }

        //#. 원거리 에너미
        if (collision.CompareTag("RangeEnemy"))
        {
            RangeTakeDamage(collision);
        }

        //#. 중간보스
        if (collision.CompareTag("BigEnemy"))
        {
            BigTakeDamage(collision);
        }
    }


    void PlayerTakeDamage(Collider2D collision)
    {
        Debug.Log("Player");
        Player player = collision.GetComponent<Player>();
        PlayerHP playerHP = collision.GetComponent<PlayerHP>();

        Vector2 knockDir = new Vector2(Random.Range(-3f, 4f), 15f);
        int damage = Random.Range(minDamage, maxDamage);
        player.ObstacleKnockback(knockDir);
        playerHP.TakeDamge(damage);
    }

    void MeleeTakeDamage(Collider2D collision)
    {
        Debug.Log("Melee");
        MeleeEnemyAI meleeEnemy = collision.GetComponent<MeleeEnemyAI>();
        MeleeEnemyHP meleeEnemyHP = collision.GetComponent<MeleeEnemyHP>();

        Vector2 knockDir = new Vector2(Random.Range(-1f, 2f), 5f);
        int damage = Random.Range(minDamage, maxDamage);
        meleeEnemy.ObstacleKnockback(knockDir);
        meleeEnemyHP.TakeDamge(damage + 10);
    }

    void RangeTakeDamage(Collider2D collision)
    {
        Debug.Log("Range");
        RangeEnemyAI rangeEnemy = collision.GetComponent<RangeEnemyAI>();
        RangeEnemyHP rangeEnemyHP = collision.GetComponent<RangeEnemyHP>();

        Vector2 knockDir = new Vector2(Random.Range(-1f, 2f), 5f);
        int damage = Random.Range(minDamage, maxDamage);
        rangeEnemy.ObstacleKnockback(knockDir);
        rangeEnemyHP.TakeDamge(damage + 10);
    }

    void BigTakeDamage(Collider2D collision)
    {
        Debug.Log("Range");
        BigEnemyAI bigEnemy = collision.GetComponent<BigEnemyAI>();
        BigEnemyHP bigEnemyHP = collision.GetComponent<BigEnemyHP>();

        Vector2 knockDir = new Vector2(Random.Range(-1f, 2f), 5f);
        int damage = Random.Range(minDamage, maxDamage);
        bigEnemy.ObstacleKnockback(knockDir);
        bigEnemyHP.TakeDamge(damage + 10);
    }
}
