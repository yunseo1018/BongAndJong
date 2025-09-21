using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Amulet : MonoBehaviour
{
    [HideInInspector] public PlayerPooler playerPooler;
    public float shotSpeed = 5f;
    public float stayTime = 8f;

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
                playerPooler.ReturnAmulet(gameObject);
                break;
            case "RangeEnemy":
                playerPooler.ReturnAmulet(gameObject);
                break;
            case "BigEnemy":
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
