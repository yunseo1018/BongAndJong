using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Accessibility;

public enum EnemyState
{
    Idle,
    Patrol,
    Chase,
    Attack,
    Die
}

public class MeleeEnemyAI : MonoBehaviour
{
    [Header("플레이어 추적 관련")]
    public Transform player;
    public float chaseRange = 5f;   //추적 시작 거리
    public float attackRange = 1f;  //공격 사거리
    public float speed = 2f;

    [Header("순찰 설정")]
    public float patrolRange = 10f;  //순찰 범위
    private Vector2 patrolTarget;   //순찰 목표 지정

    [Header("바닥 & 벽 감지")]
    public LayerMask groundLayer;
    public float wallCheckDistance = 0.5f;
    public float groundCheckDistance = 1f;

    [Header("근접 공격 설정")]
    [SerializeField] private float attackPrepTime = 1f;    // 1초 준비 딜레이
    [SerializeField] private float attackSlashTime = 0.5f;  // 휘두르는 모션 길이
    [SerializeField] private float attackMoveDistance = 0.1f; // 전진 거리
    private bool isAttacking = false;  // 이미 공격 중인지
    
    [Header("넉백 설정")]
    [SerializeField] private float knockbackPower = 0.2f;
    [SerializeField] private float knockbackTime = 0.3f;
    private float knockbackTimer = 0f;

    [Header("죽을 때 떨어뜨릴 골드")]
    [SerializeField] private GameObject goldPrefab;
    [SerializeField] private float tossForceMin = 3f;   // 최소 튀어오르는 힘
    [SerializeField] private float tossForceMax = 5f;   // 최대 튀어오르는 힘

    [Header("나머지")]
    public PlayerHP playerHP;
    [SerializeField] private RectTransform healthBarCanvas;

    private Vector3 healthBarOriginalScale;

    private Animator animator;
    private Rigidbody2D rb;

    private bool movingRight = true;     //방향 플래그
    private bool hasSpottedPlayer = false; //최초 플레이어 감지 여부 
    bool _idleWaiting = false;

    private EnemyState currentState = EnemyState.Patrol;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        //초기화
        player = PlayerManager.instace.playerHP.GetComponent<Transform>();
        playerHP = PlayerManager.instace.playerHP;

        healthBarOriginalScale = healthBarCanvas.localScale; //#. 체력바 플립 방지 코드
    }

    void OnEnable()
    {
        SetNewPatrolTargetRandom();
        currentState = EnemyState.Patrol;
    }

    void Update()
    {
        //플레이어가 죽거나, 넉백 중일땐 동작 금지
        if (KnockbackStunTimer() || playerHP.isDead)
        {
            currentState = EnemyState.Idle;
            return;
        }

        //사망, 공격 중엔 AI 동작 금지!
        if (currentState == EnemyState.Die || isAttacking) return;

        CheckState();
    }

    void FixedUpdate()
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.Patrol:
                Patrol();
                break;
            case EnemyState.Chase:
                ChasePlayer();
                break;
            case EnemyState.Attack:
                AttackPlayer();
                break;
            case EnemyState.Die:
                Die();
                break;
        }
    }

    //#. 상태 전환 로직
    void CheckState()
    {
        // 1)사망, 공격 중이면 아무 것도 하지 않음
        if (currentState == EnemyState.Die || isAttacking) return;

        // 2) 플레이어와의 거리 & 동일 층 여부 계산
        float distance = Vector2.Distance(transform.position, player.position); // x + y 거리 계산
        float distanceX = Mathf.Abs(transform.position.x - player.position.x); // x 거리 계산(공격만 사용)
        bool sameFloor = IsSameFloor();

        // 3) “추격 중”인데 층이 달라졌거나 범위 밖으로 나가면 → 즉시 Idle 전환
        if (currentState == EnemyState.Chase && (!sameFloor || distance > chaseRange))
        {
            currentState = EnemyState.Idle;
            StartCoroutine(IdleWait());
            return;
        }

        // 4) 공격 범위 & 동일 층 → Attack
        if (distanceX <= attackRange && sameFloor)   
        {
            currentState = EnemyState.Attack;
            hasSpottedPlayer = true;    //플레이어 감지 시작
            return;
        }

        // 5) 추격 범위 & 동일 층 → Chase
        if (distance <= chaseRange && sameFloor)
        {
            currentState = EnemyState.Chase;
            hasSpottedPlayer = true;    //플레이어 감지 시작
            return;
        }

        // 6) 플레이어를 한 번이라도 봐야지만 +추격중이다가 놓쳐야지 순찰 시작 → Patrol
        //if (hasSpottedPlayer && currentState != EnemyState.Patrol && currentState != EnemyState.Idle)
        //{
        //    StartCoroutine(IdleWait());
        //}
    }

    void Idle()
    {
        animator.SetBool("isWalking", false);
        rb.velocity = new Vector2(0, rb.velocity.y);    // 멈춰서

        if (!_idleWaiting && !IsStunned())
            StartCoroutine(IdleWait());
    }

    //#. 랜덤 순찰
    void Patrol()
    {
        if (isAttacking) return; //#. 공격중엔 순찰 금지

        //#. 목표로 이동
        animator.SetBool("isWalking", true);
        transform.position = Vector2.MoveTowards(transform.position, patrolTarget, speed * Time.deltaTime);

        //#. 순찰 목표에 도달하면 Idle 대기후 다시 순찰
        if (Vector2.Distance(transform.position, patrolTarget) < 0.02f)
        {
            animator.SetBool("isWalking", false);
            currentState = EnemyState.Idle;
            StartCoroutine(IdleWait());
            return;
        }

        //#. 벽 or 낭떠러지 만나면
        if (IsBlocked())
        {
            currentState = EnemyState.Idle;
            StartCoroutine(WaitAndTurn()); // 대기 후 반대 방향으로 전환
            return;
        }


        //#. 순찰 방향에 따라 시선 전환
        if (patrolTarget.x > transform.position.x && !movingRight) Flip();
        else if(patrolTarget.x < transform.position.x && movingRight) Flip();
    }

    //#. 플레이어 추격
    void ChasePlayer()
    {
        if (isAttacking) return; //#. 공격중엔 추격 금지

        //#. 계속 추격
        animator.SetBool("isWalking", true);
        //#. 플레이어 방향 알기!
        Vector2 direction = (player.position - transform.position).normalized;

        rb.velocity = new Vector2(direction.x * speed, rb.velocity.y);

        //#. 플레이어에 따라 바라보는 시선도 전환
        if (direction.x > 0 && !movingRight) Flip();
        else if(direction.x < 0 && movingRight) Flip();
    }
    
    //#. 공격
    void AttackPlayer()
    {
        if (!isAttacking)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    //#. 죽음
    public void Die()
    {
        currentState = EnemyState.Die;

        //#. Enemy가 죽었을때 Enemy 위치에서 골드 생성
        DieObjects();
    }

    //#. 죽음 보상 오브젝트 생성 
    void DieObjects()
    {
        //#. 골드
        int goldCount = Random.Range(5, 11);
        for (int i = 0; i < goldCount; i++)
        {
            float angle = Random.Range(75f, 105f) * Mathf.Deg2Rad;
            float force = Random.Range(tossForceMin, tossForceMax);
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            // 풀에서 꺼내고 위치·힘 설정
            PlayerManager.instace.objectPooler.GoldSpawn(transform.position, dir * force);
        }

        //#. 포션 
        bool postionPercent = Random.value <= 0.2;//#. 확률 20%
        if (postionPercent)
        {
            Debug.Log("포션 획득");
            float angle = Random.Range(75f, 105f) * Mathf.Deg2Rad;
            float force = Random.Range(tossForceMin, tossForceMax);
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            // 풀에서 꺼내고 위치·힘 설정
            PlayerManager.instace.objectPooler.PostionSpawn(transform.position, dir * force);
        }
    }

    //#. 시선전환
    void Flip()
    {
        //#. Flipx를 안쓰고 scale을 뒤집는 이유는 레이캐스트, 콜라이더 모든걸 한번에 손쉽게 뒤집으려고
        movingRight = !movingRight;
        //#. 전체 오브젝트 뒤집기
        Vector3 scale = transform.localScale;
        scale.x *= -1; //#. X 방향 반전
        transform.localScale = scale;

        //#. 체력바는 원본 스케일로 강제 복원
        //    UI 로컬 스케일 보정:
        //    부모스케일(parentScale.x) × UI로컬(uiX) = UI월드스케일(원본)
        //    => uiX = 원본 / parentScale.x
        Vector3 uiScale = healthBarOriginalScale;
        uiScale.x = healthBarOriginalScale.x / scale.x;
        healthBarCanvas.localScale = uiScale;
    }

    //#. 벽 & 바닥 체크 통합
    bool IsBlocked()
    {
        Vector2 wallDir = movingRight ? Vector2.right : Vector2.left;
        Vector2 groundOffset = movingRight ? Vector2.right : Vector2.left; // 낭떠러지 검사 길이
        Vector2 groundOrigin = (Vector2)transform.position + groundOffset;

        RaycastHit2D wallHit  = Physics2D.Raycast(transform.position, wallDir, wallCheckDistance, groundLayer);
        RaycastHit2D groundHit = Physics2D.Raycast(groundOrigin, Vector2.down, groundCheckDistance, groundLayer);

        Debug.DrawRay(transform.position, wallDir * wallCheckDistance, Color.red);
        Debug.DrawRay(groundOrigin, Vector2.down * groundCheckDistance, Color.green);

        return wallHit.collider != null || groundHit.collider == null;
    }

    //#. 플레이어와 적이 같은 층인지 판단
    bool IsSameFloor()
    {
        RaycastHit2D playerHit = Physics2D.Raycast(player.position, Vector2.down, 5f, groundLayer);
        RaycastHit2D enemyHIt = Physics2D.Raycast(transform.position, Vector2.down, 5f, groundLayer);

        Debug.DrawRay(player.position, Vector2.down * 5f, Color.cyan);
        Debug.DrawRay(transform.position, Vector2.down * 5f, Color.magenta);

        //#. 플레이어, 적이 땅이 인식이 될때 높이 차이를 구해 같은 층인지 판단
        if(playerHit.collider != null && enemyHIt.collider != null)
        {
            float yDiff = Mathf.Abs(playerHit.point.y - enemyHIt.point.y);
            return yDiff <= 0.01f;
        }

        return false;
    }

    //#. 벽 or 낭떠러지 만났을때
    IEnumerator WaitAndTurn()
    {
        yield return new WaitForSeconds(0.5f);  //숨 고르기
        Flip();
        SetNewPatrolTargetDirectional();    //반대 방향으로 순찰
        currentState = EnemyState.Patrol;
    }

    //#. 목표에 도달하여 숨고를때
    IEnumerator IdleWait()
    {
        _idleWaiting = true;

        SetNewPatrolTargetRandom();                 //새로운 랜덤 순찰 목표
        yield return new WaitForSeconds(Random.Range(1f,2f));   //숨 고르기
        currentState = EnemyState.Patrol;

        _idleWaiting = false;
    }

    //#. 어택 루틴
    IEnumerator AttackRoutine()
    {
        // 1) 한 번만 실행
        isAttacking = true;
        rb.velocity = Vector2.zero;   // 멈춰서
        animator.SetBool("isWalking", false);

        //#. 랜덤으로 1~3회 콤보
        int comboCount = Random.Range(1, 4);
        //Debug.Log($"콤보 : {comboCount}");
        for (int i = 0; i < comboCount; i++)
        {
            if (playerHP.isDead) yield break; //#.플레이어 죽으면 공격중단!

            float distance = Vector2.Distance(transform.position ,player.position);  // x + y 거리 계산
            float distanceX = Mathf.Abs(transform.position.x - player.position.x); // x 거리 계산(공격만 사용)
            // 이 조건중 하나라도 해당되면 공격 중단
            if (distanceX > attackRange || !IsSameFloor() || IsStunned())
            {
                //Debug.Log("플레이어를 놓침");
                isAttacking = false;
                currentState = EnemyState.Idle;
                StartCoroutine(IdleWait());
                yield break;
            }

            //#. 시작전 방향 세팅
            if (player.position.x > transform.position.x && !movingRight) Flip();
            else if (player.position.x < transform.position.x && movingRight) Flip();

            // 2) 준비 모션
            animator.SetTrigger("AttackReady");
            float prepTimer = 0f;
            while (prepTimer < attackPrepTime)
            {
                // 넉백 당하면 즉시 취소
                if (IsStunned())
                {
                    isAttacking = false;
                    currentState = EnemyState.Idle;
                    yield break;
                }

                // 이동 억제
                rb.velocity = new Vector2(0f, rb.velocity.y);

                prepTimer += Time.deltaTime;
                yield return null;
            }

            // 3) 실제 휘두르기 (취소되지 않았다면)
            animator.SetTrigger("AttackSlash");
            // 슬래시가 실행되는 프레임에 attackMoveDistance만큼 전진
            float dir = movingRight ? 1f : -1f;
            Vector2 target = rb.position + new Vector2(dir * attackMoveDistance, 0f);
            rb.MovePosition(target);
            yield return new WaitForSeconds(attackSlashTime);
        }

        // 4) 피격 없었다면 Idle로 전환하고 1초 쉼
        rb.velocity = new Vector2(0, rb.velocity.y);
        if (!IsStunned())
        {
            currentState = EnemyState.Idle;
            yield return new WaitForSeconds(1f);
        }

        // 5) 루틴 종료 & 다음 상태 설정
        isAttacking = false;
        currentState = IsStunned() ? EnemyState.Idle : EnemyState.Chase;
    }

    //#. 방향 고정해서 목표 생성 (벽/낭떠러지 만났을 때)
    void SetNewPatrolTargetDirectional()
    {
        const float minDistance = 4f;
        // 현재 반전된 movingRight 값만 사용
        float sign = movingRight ? 1f : -1f;
        float offset = Random.Range(minDistance, patrolRange) * sign;
        patrolTarget = new Vector2(transform.position.x + offset, transform.position.y);
    }

    //#. 완전 랜덤 방향으로 목표 생성 (목표 도달 시)
    void SetNewPatrolTargetRandom()
    {
        const float minDistance = 4f;
        // Random.value : 0.0부터 1.0 사이의 부동소수점 난수를 반환
        float sign = Random.value > 0.5f ? 1f : -1f; // 50% 확률로 좌우 결정
        float randomOffset = Random.Range(minDistance, patrolRange) * sign;
        patrolTarget = new Vector2(transform.position.x + randomOffset, transform.position.y);
    }

    //#. Obstacle 넉백 처리
    public void ObstacleKnockback(Vector2 forceSource)
    {
        SoundManager.instance.SoundPlayer(SoundType.EnemyHit);

        // 2) 즉시 넉백 물리 이동
        rb.velocity = Vector2.zero;
        rb.AddForce(forceSource, ForceMode2D.Impulse);

        // 3) 히트 애니메이션
        animator.SetTrigger("isHit");
    }
    
    //#. 넉백 처리
    public void ApplyKnockback(Vector2 forceSource)
    {
        // 1) 스턴 타이머 초기화
        knockbackTimer = knockbackTime;
        currentState = EnemyState.Idle;

        //#. 넉백 당할 때 플레이어 쪽으로 바라보게
        /*bool shouldFaceRight = forceSource.x > transform.position.x;
        if (shouldFaceRight && !movingRight || !shouldFaceRight && movingRight)
            Flip();*/

        // 2) 즉시 넉백 물리 이동
        rb.velocity = Vector2.zero;
        int dir = transform.position.x - forceSource.x > 0 ? 1 : -1;
        rb.MovePosition(rb.position + Vector2.right * dir * knockbackPower);

        // 3) 히트 애니메이션
        animator.SetTrigger("isHit");
    }


    // 넉백 타이머 업데이트마다 마지막 피격 받았을 때의 타임을 갱신
    bool KnockbackStunTimer()
    {
        if(knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            currentState = EnemyState.Idle;
            return true;
        }

        return false;
    }

    // 넉백 스턴 중인지 여부만 알려줌
    bool IsStunned()
    {
        return knockbackTimer > 0f;
    }
}
