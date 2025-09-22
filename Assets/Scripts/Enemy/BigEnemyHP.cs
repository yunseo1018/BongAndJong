using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BigEnemyHP : MonoBehaviour
{
    [Header("# Scripts")]
    public BigEnemyAI bigEnemyAI;
    [HideInInspector] public StackManager addStack;
    [HideInInspector] public DamagePopupPooler popupPool;
    [HideInInspector] public EnemyPooler enemyPooler;

    [Header("# 체력바 UI")]
    public Slider enemyHpBar;
    [SerializeField] private int maxHealth = 300;
    [SerializeField] private int currentHealth;

    [Header("# Attack")]
    public bool isAttack;
    [SerializeField] private int minAttackDamage = 5;
    [SerializeField] private int maxAttackDamage = 10;
    private float hideDelay = 20f;
    private float timer;

    void Start()
    {
        addStack = PlayerManager.instace.stackHP;
        popupPool = PlayerManager.instace.dmgPopupPooler;
        enemyPooler = GetComponentInParent<EnemyPooler>();
    }

    void LateUpdate()
    {
        //#. 회전값 없음
        transform.rotation = Quaternion.identity;
    }

    void OnEnable()
    {
        currentHealth = maxHealth;
        enemyHpBar.maxValue = maxHealth;
        enemyHpBar.value = maxHealth;

        // 체력바 비활성화
        enemyHpBar.gameObject.SetActive(false);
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //#. Attack 피격당함
        if (collision.gameObject.name == "Attack")
        {
            addStack.Attack();
        }
    }

    public void TakeDamge(int damge)
    {
        SoundManager.instance.SoundPlayer(SoundType.EnemyHit);

        currentHealth -= damge;

        //#. 죽음
        if (currentHealth <= 0)
        {
            Die();
            StopAllCoroutines();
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
        PlayerManager.instace.killCount++;
        bigEnemyAI.Die();

        //#. Enemy가 죽었을때 Enemy 위치에서 골드 생성
        bigEnemyAI.DieObjects();
        bigEnemyAI.animator.SetTrigger("isDie");
    }

    //애니메이션 이벤트 참조
    void SelfReturn()
    {
        //#. 오브젝트 파괴
        enemyPooler.ReturnBig(gameObject);
    }
}
