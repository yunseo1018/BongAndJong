using System.Collections;
using UnityEditor.U2D.Aseprite;
using UnityEngine;
using UnityEngine.UI;

public class MeleeEnemyHP : MonoBehaviour
{
    [Header("Scripts")]
    public StackManager addStack;
    public MeleeEnemyAI meleeEnemyAI;
    public DamagePopupPooler popupPool;

    [Header("체력바 UI")]
    public Slider enemyHpBar;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;
    [SerializeField] private GameObject enemyDestroy;

    private float hideDelay = 20f;
    private float timer;
    private bool canBeHit = true;
    
    void Start()
    {
        //초기화
        addStack = PlayerManager.instace.stackHP;
        popupPool = PlayerManager.instace.dmgPopupPooler;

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
        //#. Attack 피격당함
        if (collision.gameObject.name == "Attack" && canBeHit)
        {
            addStack.Attack();
            meleeEnemyAI.ApplyKnockback(collision.transform.position);
            //StartCoroutine(HitInvulnerability());
        }

        Player player = collision.GetComponent<Player>();
        PlayerHP playerHP = collision.GetComponent<PlayerHP>();

        if (player == null && playerHP == null) { return; }
        
        if (player.playerSkill.useParrying && collision.CompareTag("Player"))
        {
            StartCoroutine(ParryingJudgment(player, playerHP));
        }
        else
        {
            playerHP.TakeDamge(Random.Range(5, 10));
            player.ApplyKnockback(transform.position);
        }

        //#. 플레이어 공격!!
        //if (collision.CompareTag("Player"))
        //{
        //    Debug.Log("적이 먼저 공격함");
        //    PlayerHP playerHP = collision.GetComponent<PlayerHP>();
        //    playerHP.TakeDamge(Random.Range(5, 10));
        //    Player player = collision.GetComponent<Player>();
        //    player.ApplyKnockback(transform.position);
        //}
    }

    //#. 패링 성공 여부 판단
    IEnumerator ParryingJudgment(Player player, PlayerHP playerHP)
    {
        //#. 바로 판단을 해버리면 패링 성공해도 적이 먼저 어택 판정됨, 그래서 시간 타임 주기 
        yield return new WaitForSeconds(0.2f);
        if (player.parryingLogic.isParryingSuccess)
        { 
            Debug.Log("패링성공");
        }
        else
        {
            Debug.Log("패링실패");
            playerHP.TakeDamge(Random.Range(5, 10));
            player.ApplyKnockback(transform.position);
        }
    }

    IEnumerator HitInvulnerability()
    {
        // 중복 공격 당하는거 방지하기 위해 한번 공격했을때 한번만 공격당하게 하는건데
        // 필요한지 잘 모르겠어서 보류
        // 잠깐 무적: 0.2초 동안 추가 피격 무시
        canBeHit = false;
        yield return new WaitForSeconds(0.5f);
        canBeHit = true;
    }

    public void TakeDamge(int damge)
    {
        currentHealth -= damge;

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

        if(meleeEnemyAI != null)
        {
            meleeEnemyAI.Die();//애니메이션 실행
        }

        //#. 오브젝트 파괴, 파괴 이펙트 생성 
        Destroy(gameObject);
        Instantiate(enemyDestroy, transform.position, Quaternion.identity);
    }
}
