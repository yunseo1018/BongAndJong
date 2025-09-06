using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public int damage = 5;
    public float changeTime = 2.5f;
    public string layer;
    private int originalLayer;

    void Start()
    {
        originalLayer = gameObject.layer;    
    }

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
    }


    void PlayerTakeDamage(Collider2D collision)
    {
        Debug.Log("Player");
        Player player = collision.GetComponent<Player>();
        PlayerHP playerHP = collision.GetComponent<PlayerHP>();

        Vector2 knockDir = new Vector2(Random.Range(-3f, 4f), 15f);
        player.ObstacleKnockback(knockDir);
        playerHP.TakeDamge(damage);
        StartCoroutine(ChangeLayer(collision, player.originalLayer));
    }

    void MeleeTakeDamage(Collider2D collision)
    {
        Debug.Log("Melee");
        MeleeEnemyAI meleeEnemy = collision.GetComponent<MeleeEnemyAI>();
        MeleeEnemyHP meleeEnemyHP = collision.GetComponent<MeleeEnemyHP>();

        Vector2 knockDir = new Vector2(Random.Range(-1f, 2f), 5f);
        meleeEnemy.ObstacleKnockback(knockDir);
        meleeEnemyHP.TakeDamge(damage);
        StartCoroutine(ChangeLayer(collision, meleeEnemy.originalLayer));
    }

    void RangeTakeDamage(Collider2D collision)
    {
        Debug.Log("충돌");
        RangeEnemyAI rangeEnemy = collision.GetComponent<RangeEnemyAI>();
        RangeEnemyHP rangeEnemyHP = collision.GetComponent<RangeEnemyHP>();

        Vector2 knockDir = new Vector2(Random.Range(-1f, 2f), 5f);
        //player.ObstacleKnockback(knockDir);
        rangeEnemyHP.TakeDamge(damage);
        //StartCoroutine(ChangeLayer(collision,));
    }

    IEnumerator ChangeLayer(Collider2D collision, int layerNum)
    {
        collision.gameObject.layer = LayerMask.NameToLayer(layer);
        yield return new WaitForSeconds(changeTime);
        collision.gameObject.layer = layerNum;
    }
}
