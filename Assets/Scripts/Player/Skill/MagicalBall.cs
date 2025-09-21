using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicalBall : MonoBehaviour
{
    [HideInInspector] public PlayerPooler playerPooler;
    public float shotSpeed = 5f;
    public float stayTime = 3f;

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
        switch (collision.tag)
        {
            case "MeleeEnmey":

                break;
            case "RangeEnemy":

                break;
            case "BigEnemy":

                break;
            case "BossEnemy":

                break;
        }

    }

    void ReturnSelf()
    {
        playerPooler.ReturnMagicBall(gameObject);
    }

}
