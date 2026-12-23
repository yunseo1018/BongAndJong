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

    [Header("Patrol Tuning")]
    [SerializeField] float arriveDistance = 0.12f; // 목표 도착 허용 거리
    [SerializeField] float flipDeadzone = 0.05f; // 플립(시선 전환) 데드존
    [SerializeField] float blockedDebounce = 0.10f; // 막힘 판정 누적시간(초)
    float _blockedAccum = 0f;                        // 내부 누적용

    [Header("지면 스냅(덜컹 방지)")]
    [SerializeField] float groundSnapDist = 0.35f;   // 발 아래 레이 길이
    [SerializeField] float groundStickSpeed = 20f;   // 지면에 붙는 속도
    [SerializeField] float footSkin = 0.02f;         // 발바닥 여유

    [Header("스턱 가드(제자리 뛰기 방지)")]
    [SerializeField] float stuckCheckInterval = 0.5f; // 검사 주기
    [SerializeField] float minProgressX = 0.03f;      // 이만큼도 못 움직였으면 스턱
    float _stuckTimer;
    float _lastStuckX;
    private float _footOffsetY;

    [Header("넉백 설정")]
    [SerializeField] private float knockbackPower = 0.2f;
    [SerializeField] private float knockbackTime = 0.3f;
    private float knockbackTimer = 0f;

    [Header("죽을 때 떨어뜨릴 골드")]
    [SerializeField] private GameObject goldPrefab;
    [SerializeField] private float tossForceMin = 3f;   // 최소 튀어오르는 힘
    [SerializeField] private float tossForceMax = 5f;   // 최대 튀어오르는 힘

    [Header("# Effects")]
    public GameObject shockFx;   // 감전(스턴) 이펙트

    [Header("나머지")]
    public PlayerHP playerHP;
    [SerializeField] private RectTransform healthBarCanvas;

    private Vector3 healthBarOriginalScale;

    private Animator animator;
    private Rigidbody2D rb;
    Collider2D coll;
    public Collider2D attackColl;

    private bool movingRight = true;     //방향 플래그
    bool _idleWaiting = false;

    private EnemyState currentState = EnemyState.Patrol;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();

        // 물리 이동이 보기에 더 부드럽게
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.freezeRotation = true;

        // 지면 스냅용 발바닥 오프셋
        _footOffsetY = coll ? coll.bounds.extents.y + footSkin : 0.5f;
    }

    void Start()
    {
        //초기화
        player = PlayerManager.instance.playerHP.GetComponent<Transform>();
        playerHP = PlayerManager.instance.playerHP;

        healthBarOriginalScale = healthBarCanvas.localScale; //#. 체력바 플립 방지 코드
    }

    // 소환 초기화(풀에서 꺼낼 때 호출)
    public void ResetOnSpawn()
    {
        // 1) 코루틴/플래그 리셋
        StopAllCoroutines();
        isAttacking = false;
        knockbackTimer = 0f;
        _idleWaiting = false;
        currentState = EnemyState.Idle;

        // 2) 물리 리셋
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.Sleep();   // 내부 상태 초기화
        rb.WakeUp();

        // 3) 애니메이터 리셋
        animator.Rebind();
        animator.Update(0f);
        animator.SetBool("isWalking", false);

        // 4) 기본 바라보는 방향으로 강제 세팅(이전 스폰의 flip 잔상 제거)
        SetFacing(true);

        // 5) 순찰 목표 미리 선정 후, 잠깐 Idle → Patrol
        SetNewPatrolTargetRandom();
        StartCoroutine(SpawnIdleThenPatrol());
    }

    IEnumerator SpawnIdleThenPatrol()
    {
        // 소환 직후 버벅임/튀는 현상 방지용 잠깐 멈춤
        animator.SetBool("isWalking", false);
        rb.velocity = new Vector2(0f, rb.velocity.y);

        yield return new WaitForSeconds(0.5f);

        currentState = EnemyState.Patrol;
    }

    void SetFacing(bool faceRight)
    {
        movingRight = faceRight;
        var s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (faceRight ? 1 : -1);
        transform.localScale = s;
    }

    void OnEnable()
    {
        ResetOnSpawn();
    }

    void OnDisable()
    {
        // 0) 코루틴/인보크 정리
        StopAllCoroutines();
        CancelInvoke();

        // 1) 플래그/타이머 초기화
        isAttacking = false;
        _idleWaiting = false;
        knockbackTimer = 0f;

        // 2) 상태 리셋
        currentState = EnemyState.Idle;

        // 3) 물리 리셋 (다음 활성화 때 튀지 않도록)
        if (rb)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            // 필요하면 다음 2줄도 사용 (보통은 굳이 안 꺼도 OK)
            // rb.Sleep();
            // rb.WakeUp();
        }

        // 4) 애니메이터 리셋
        if (animator)
        {
            // 다음 활성화 때 깔끔하게 시작되도록 트리거/불린 정리
            animator.ResetTrigger("AttackReady");
            animator.ResetTrigger("AttackSlash");
            animator.ResetTrigger("isHit");
            animator.SetBool("isWalking", false);

            // 바로 비활성화 직전에 강제로 원점 재평가하고 싶다면(선택):
            // animator.Rebind();
            // animator.Update(0f);
        }

        // 5) 히트 콜라이더/기타 이펙트 끄기 (이벤트 누락 대비 - 있으면)
        attackColl.enabled = false;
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
            return;
        }

        // 5) 추격 범위 & 동일 층 → Chase
        if (distance <= chaseRange && sameFloor)
        {
            currentState = EnemyState.Chase;
            return;
        }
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
        if (isAttacking) return;

        animator.SetBool("isWalking", true);

        Vector2 cur = rb.position;
        float dx = patrolTarget.x - cur.x;
        float adx = Mathf.Abs(dx);

        // 1) X 도착 판정: 남은 X가 충분히 작으면 스냅 + Idle 대기
        if (adx <= arriveDistance)
        {
            Vector2 final = ComputeGroundSnappedPosition(patrolTarget.x, cur.y);
            rb.MovePosition(final);

            animator.SetBool("isWalking", false);
            currentState = EnemyState.Idle;

            if (!_idleWaiting) StartCoroutine(IdleWait());
            _blockedAccum = 0f;
            StuckReset();
            return;
        }

        // 2) 플립 데드존: 충분히 차이 날 때만 방향 전환
        if (adx > flipDeadzone)
        {
            bool wantRight = dx > 0f;
            if (wantRight != movingRight) Flip();
        }

        // 3) 막힘(벽/낭떠러지) 디바운스
        if (IsBlocked())
        {
            _blockedAccum += Time.fixedDeltaTime;
            if (_blockedAccum >= blockedDebounce)
            {
                animator.SetBool("isWalking", false);
                currentState = EnemyState.Idle;
                if (!_idleWaiting) StartCoroutine(WaitAndTurn());
                _blockedAccum = 0f;
                StuckReset();
                return;
            }
        }
        else _blockedAccum = 0f;

        // 4) 이동: X만 이동, Y는 지면 스냅으로 보정
        float nextX = Mathf.MoveTowards(cur.x, patrolTarget.x, speed * Time.fixedDeltaTime);
        Vector2 next = ComputeGroundSnappedPosition(nextX, cur.y);
        rb.MovePosition(next);

        // 5) 스턱 가드(제자리 뛰기 방지)
        StuckGuard();
    }

    // 지면 스냅(덜컹 방지): 발 아래로 쏴서 지면 높이에 부드럽게 맞춤
    Vector2 ComputeGroundSnappedPosition(float nextX, float curY)
    {
        Vector2 origin = new Vector2(nextX, curY + 0.1f);
        var hit = Physics2D.Raycast(origin, Vector2.down, groundSnapDist, groundLayer);
        if (hit.collider != null && rb.velocity.y <= 0.01f)
        {
            float targetY = hit.point.y + _footOffsetY;
            float newY = Mathf.MoveTowards(curY, targetY, groundStickSpeed * Time.fixedDeltaTime);
            return new Vector2(nextX, newY);
        }
        return new Vector2(nextX, curY);
    }

    void StuckGuard()
    {
        _stuckTimer += Time.fixedDeltaTime;
        if (_stuckTimer < stuckCheckInterval) return;

        float curX = rb.position.x;
        float progressed = Mathf.Abs(curX - _lastStuckX);

        if (animator.GetBool("isWalking") && progressed < minProgressX && !IsStunned())
        {
            // 순찰 리셋: 잠깐 숨 고르고 방향 전환
            animator.SetBool("isWalking", false);
            currentState = EnemyState.Idle;
            if (!_idleWaiting) StartCoroutine(WaitAndTurn());
            _blockedAccum = 0f;
        }

        StuckReset();
    }

    void StuckReset()
    {
        _stuckTimer = 0f;
        _lastStuckX = rb.position.x;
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
        int goldCount = Random.Range(3, 6);
        for (int i = 0; i < goldCount; i++)
        {
            float angle = Random.Range(75f, 105f) * Mathf.Deg2Rad;
            float force = Random.Range(tossForceMin, tossForceMax);
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            // 풀에서 꺼내고 위치·힘 설정
            PlayerManager.instance.objectPooler.GoldSpawn(transform.position, dir * force);
        }

        //#. 포션 
        bool postionPercent = Random.value <= 0.1;//#. 확률 20%
        if (postionPercent)
        {
            float angle = Random.Range(75f, 105f) * Mathf.Deg2Rad;
            float force = Random.Range(tossForceMin, tossForceMax);
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            // 풀에서 꺼내고 위치·힘 설정
            PlayerManager.instance.objectPooler.PostionSpawn(transform.position, dir * force);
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
        Vector2 groundOrigin = (Vector2)transform.position + (groundOffset * 1.2f);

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
    public void ApplyKnockback(Vector2 forceSource, float stunTime, bool playShockFx = false)
    {
        // 1) 스턴 타이머 초기화
        knockbackTime = stunTime;
        knockbackTimer = knockbackTime;
        currentState = EnemyState.Idle;

        float extraKnockback = RuntimeStatsAggregator.instance.stats.add.knockback;
        float finalKnockback = knockbackPower + extraKnockback;

        /* #. 넉백 당할 때 플레이어 쪽으로 바라보게
        bool shouldFaceRight = forceSource.x > transform.position.x;
        if (shouldFaceRight && !movingRight || !shouldFaceRight && movingRight)
            Flip();*/

        // 2) 즉시 넉백 물리 이동
        rb.velocity = Vector2.zero;
        int dir = transform.position.x - forceSource.x > 0 ? 1 : -1;
        rb.MovePosition(rb.position + Vector2.right * dir * finalKnockback);

        // 3) 히트 애니메이션
        animator.SetTrigger("isHit");

        if (playShockFx && shockFx)
        {
            shockFx.SetActive(true);
        }
    }

    //#. 매직볼 넉백시
    public void MagicBallKnockback()
    {
        // 1) 스턴 타이머 초기화
        knockbackTimer = knockbackTime;
        currentState = EnemyState.Idle;

        // 2) 속도 멈춤
        rb.velocity = Vector2.zero;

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
