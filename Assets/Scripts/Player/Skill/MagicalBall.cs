using UnityEngine;

public class MagicalBall : MonoBehaviour
{
    [HideInInspector] public PlayerPooler playerPooler;

    [Header("# 오브젝트 참조")]
    public float minDamage = 20;
    public float maxDamage = 30;
    public float shotSpeed = 5f;
    public float stayTime = 3f;

    float totalDamage = 0;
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
        //  1) 랜덤 베이스 데미지
        float baseDamage = Random.Range(minDamage, maxDamage);

        //  2) 스킬 배율 반영
        float skillMul = RuntimeStatsAggregator.instance?.stats.mul.skillDamage ?? 1f;
        totalDamage = baseDamage * skillMul;

        // 최종 int 변환
        int finalDamage = Mathf.RoundToInt(totalDamage);

        switch (collision.tag)
        {
            case "MeleeEnemy":
                MeleeEnemyAI meleeLogic = collision.GetComponent<MeleeEnemyAI>();
                meleeLogic.ApplyKnockback(transform.position);
                MeleeEnemyHP meleeHP = collision.GetComponent<MeleeEnemyHP>();
                Debug.Log("근접");
                meleeHP.TakeDamge(finalDamage);
                break;
            case "RangeEnemy":
                Debug.Log("원거리");
                RangeEnemyAI rangeLogic = collision.GetComponent<RangeEnemyAI>();
                rangeLogic.ApplyKnockback(transform.position);
                RangeEnemyHP RangeHP = collision.GetComponent<RangeEnemyHP>();
                RangeHP.TakeDamge(finalDamage);
                break;
            case "BigEnemy":
                BigEnemyHP bigHP = collision.GetComponent<BigEnemyHP>();
                bigHP.TakeDamge(finalDamage);
                break;
            case "BossEnemy":
                BossEnemyHP bossHp = collision.GetComponent<BossEnemyHP>();
                bossHp.TakeDamge(finalDamage);
                break;
            case "Ground":
            case "Floor":
                playerPooler.ReturnMagicBall(gameObject);
                break;
        }

    }

    void ReturnSelf()
    {
        if(gameObject.activeSelf)
            playerPooler.ReturnMagicBall(gameObject);
    }

}
