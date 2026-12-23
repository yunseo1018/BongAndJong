using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MeleeEnemyHP : MonoBehaviour
{
    [Header("# Scripts")]
    public MeleeEnemyAI meleeEnemyAI;
    [HideInInspector] public StackManager addStack;
    [HideInInspector] public DamagePopupPooler popupPool;
    [HideInInspector] public EnemyPooler enemyPooler;

    [Header("# 체력바 UI")]
    public Slider enemyHpBar;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;
    [SerializeField] private GameObject enemyDestroy;

    [Header("# Attack")]
    public bool isAttack;
    [SerializeField] private int minAttackDamage = 5;
    [SerializeField] private int maxAttackDamage = 10;
    private float hideDelay = 20f;
    private float timer;
    private int orginLayer;

    [Header("# Effects")]
    public GameObject executeFx; // 처형 이펙트 

    private void Awake()
    {
        orginLayer = gameObject.layer;
    }

    void Start()
    {
        //초기화
        addStack = PlayerManager.instance.stackHP;
        popupPool = PlayerManager.instance.dmgPopupPooler;
        enemyPooler = GetComponentInParent<EnemyPooler>();
    }

    void OnEnable()
    {
        currentHealth = maxHealth;
        enemyHpBar.maxValue = maxHealth;
        enemyHpBar.value = maxHealth;

        // 체력바 비활성화
        enemyHpBar.gameObject.SetActive(false); 
    }

    void OnDisable()
    {
        StopAllCoroutines();
        gameObject.layer = orginLayer;
    }

    void LateUpdate()
    {
        //#. 회전값 없음
        transform.rotation = Quaternion.identity; 
    } 


    void Update()
    {
        //#. 1.activeSelf : 자기 자신이 활성화 되어 있느는 확인 
        //#. 2. activeInHierarchy : 부포 포함 전체가 활성화 되어 있는지 확인
        if (enemyHpBar.gameObject.activeSelf)
        {
            timer += Time.deltaTime;

            //#. hideDelay 타임동안 피격없으면 체력바 비활성화
            if (timer >= hideDelay)
            {
                enemyHpBar.gameObject.SetActive(false);
            }
        }
    }

    //테스트 중~~!!
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("MagicBall"))
        {
            //StartCoroutine(MagicBallKnockback());
        }

        //#. 플레이어에게 피격당함
        if (collision.CompareTag("Attack"))
        {
            addStack.Attack();
            meleeEnemyAI.ApplyKnockback(collision.transform.position, 0.7f);
        }

        Player player = collision.GetComponent<Player>();
        PlayerHP playerHP = collision.GetComponent<PlayerHP>();

        if (player == null && playerHP == null) { return; }
        
        if (player.playerSkill.useParrying && collision.CompareTag("Player")) //#. 패링 판단
        {
            StartCoroutine(ParryingJudgment(player, playerHP));
        }
        else // #. 적 -> 플레이어 공격
        {
            int attackDamage = Random.Range(minAttackDamage, maxAttackDamage);
            playerHP.TakeDamge(attackDamage);
            player.ApplyKnockback(transform.position);
            StartCoroutine(AttackSuccess());
        }
    }

    //#. 매직볼 넉백시
    //IEnumerator MagicBallKnockback()
    //{
    //    gameObject.layer = LayerMask.NameToLayer("NoMagicBall");
    //    yield return new WaitForSeconds(2f);
    //    gameObject.layer = orginLayer;
    //}

    //#. 패링 성공 여부 판단
    IEnumerator ParryingJudgment(Player player, PlayerHP playerHP)
    {
        //#. 바로 판단을 해버리면 패링 성공해도 적이 먼저 어택 판정됨, 그래서 시간 타임 주기 
        yield return new WaitForSeconds(0.2f);
        if (!player.parryingLogic.isParryingSuccess)
        { 
            int attackDamage = Random.Range(minAttackDamage, maxAttackDamage);
            playerHP.TakeDamge(attackDamage);
            player.ApplyKnockback(transform.position);
        }
    }

    //성공 했을때. 플레이어 패링때 필요한 로직
    IEnumerator AttackSuccess()
    {
        isAttack = true;
        yield return new WaitForSeconds(0.5f);
        isAttack = false;
    }

    //#. 월도 아이템 있는지 확인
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

    public void TakeDamge(int damge)
    {
        currentHealth -= damge;
        SoundManager.instance.SoundPlayer(SoundType.EnemyHit);

        // 체력 퍼센트 계산
        float hpPercent = (float)currentHealth / maxHealth;

        currentHealth = Mathf.Max(0, currentHealth);
        enemyHpBar.value = currentHealth;

        //#. 피격시 체력바 활성화
        enemyHpBar.gameObject.SetActive(true);
        timer = 0;

        ShowDamageText_OnEnemy(damge);

        // --- 처형 판정 ---
        if (HasItem("32")) // 아이템 32 보유 여부
        {
            bool canExecute = Random.value < 0.02f && hpPercent <= 0.3f;
            if (canExecute && executeFx != null)
            {
                executeFx.SetActive(true);  // 처형 이펙트 활성화만
                Invoke("Die", 0.3f);
            }
        }

        //#. 죽음
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //#. 적 데미지 팝업
    void ShowDamageText_OnEnemy(int damge)
    {
        GameObject popup = popupPool.GetPopup();
        Vector3 spawnPos = transform.position + new Vector3(0, 1.5f, 0);
        DamgePopup popupScript = popup.GetComponent<DamgePopup>();
        popupScript.Setup(damge, spawnPos, popupPool, Color.yellow);
    }

    void Die()
    {
        if (gameObject.activeSelf)
        {
            addStack.Kill();
            PlayerManager.instance.killCount++;

            if (meleeEnemyAI != null)
            {
                meleeEnemyAI.Die();//애니메이션 실행
            }

            //#. 오브젝트 파괴, 파괴 이펙트 생성 
            Instantiate(enemyDestroy, transform.position, Quaternion.identity);
            enemyPooler.ReturnMelee(gameObject);
        }
    }
}
