using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RangeEnemyHP : MonoBehaviour
{
    [Header("Scripts")]
    public RangeEnemyAI rangeEnemyAI;
    [HideInInspector] public StackManager addStack;
    [HideInInspector] public DamagePopupPooler popupPool;
    [HideInInspector] public EnemyPooler enemyPooler;

    [Header("체력바 UI")]
    public Slider enemyHpBar;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;
    [SerializeField] private GameObject enemyDestroy;

    private float hideDelay = 20f;
    private float timer;
    private bool canBeHit = true;
    private int orginLayer;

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
            StartCoroutine(MagicBallKnockback());

        //#. Attack 피격당함
        if (collision.gameObject.name == "Attack" && canBeHit)
        {
            addStack.Attack();
            rangeEnemyAI.ApplyKnockback(collision.transform.position);
            //StartCoroutine(HitInvulnerability());
        }
    }

    //#. 매직볼 넉백시
    IEnumerator MagicBallKnockback()
    {
        gameObject.layer = LayerMask.NameToLayer("NoMagicBall");
        yield return new WaitForSeconds(2f);
        gameObject.layer = orginLayer;
    }

    //#. 보류
    IEnumerator HitInvulnerability()
    {
        // 잠깐 무적: 0.2초 동안 추가 피격 무시
        canBeHit = false;
        yield return new WaitForSeconds(0.5f);
        canBeHit = true;
    }

    public void TakeDamge(int damge)
    {
        currentHealth -= damge;
        SoundManager.instance.SoundPlayer(SoundType.EnemyHit);

        //#. 죽음
        if (currentHealth <= 0)
        {
            Die();
        }

        currentHealth = Mathf.Max(0, currentHealth);
        enemyHpBar.value = currentHealth;

        //#. 피격시 체력바 활성화
        enemyHpBar.gameObject.SetActive(true);
        timer = 0;

        ShowDamageText_OnEnemy(damge);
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
        addStack.Kill();
        PlayerManager.instance.killCount++;

        if (rangeEnemyAI != null)
        {
            rangeEnemyAI.Die();//애니메이션 실행
        }

        //#. 오브젝트 파괴, 파괴 이펙트 생성 
        enemyPooler.ReturnRange(gameObject);
        Instantiate(enemyDestroy, transform.position, Quaternion.identity);
    }
}

