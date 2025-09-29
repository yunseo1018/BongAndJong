using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BossEnemyHP : MonoBehaviour
{
    public GameObject protect;

    [HideInInspector] public StackManager addStack;
    [HideInInspector] public DamagePopupPooler popupPool;

    [Header("# 체력바 UI")]
    public Slider enemyHpBar;
    [SerializeField] private int maxHealth = 1000;
    [SerializeField] private int currentHealth;
    public bool isDead;

    private bool isProtect = true;
    
    Collider2D coll;
    Animator animator;

    void Awake()
    {
        coll = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();

        currentHealth = maxHealth;
        enemyHpBar.maxValue = maxHealth;
        enemyHpBar.value = maxHealth;

        isProtect = false;
        coll.enabled = true;
    }

    void Start()
    {
        addStack = PlayerManager.instance.stackHP;
        popupPool = PlayerManager.instance.dmgPopupPooler;

        //#. 초기화
        //Protect();
    }

    void OnEnable()
    {
        enemyHpBar.gameObject.SetActive(true);
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //#. 플레이어에게 피격당함
        if (collision.gameObject.name == "Attack")
        {
            addStack.Attack();
        }
    }

    //#. 애니메이션 이벤트 참조
    void BreakProtect()
    {
        coll.enabled = true;
        isProtect = false;
        protect.SetActive(isProtect);
    }

    //#. 애니메이션 이벤트 참조
    void Protect()
    {
        coll.enabled = false;
        isProtect = true;
        protect.SetActive(isProtect);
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
        isDead = true;
        animator.SetTrigger("isDie");
        gameObject.layer = LayerMask.NameToLayer("EnemyDie");
        PlayerManager.instance.killCount++;
    }

    void EndGame()
    {
        Destroy(gameObject);
    }

    
}
