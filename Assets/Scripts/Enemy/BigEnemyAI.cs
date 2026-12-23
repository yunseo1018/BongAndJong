using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum EnemySkill { None, Dash, GroundSlam, Punch }
public enum BigEnemyState
{
    Idle,
    Patrol,
    Chase,
    Attack,
    Die
}

public class BigEnemyAI : MonoBehaviour
{
    [Header("# Refs")]
    public Transform player;
    [HideInInspector] public Animator animator;
    Rigidbody2D rb;
    Collider2D coll;

    // MeleeEnemyAI 내부에 추가
    [Header("스킬 공통")]
    [SerializeField] private bool requireSameFloor = true; // 같은 층일 때만 사용
    [SerializeField] private float reaimYawTime = 0.05f;    // 시전 직전 미세 조준

    [Header("돌진(Dash)")]
    [SerializeField] private float dashMinRange = 1.4f;
    [SerializeField] private float dashMaxRange = 5.0f;
    [SerializeField] private float dashWindup = 0.15f;
    [SerializeField] private float dashSpeed = 8f;
    [SerializeField] private float dashTime = 0.25f;
    [SerializeField] private float dashCooldown = 2.0f;
    [SerializeField] private float nextDashTime = 0f;

    [Header("지면강타(Slam)")]
    [SerializeField] private float slamRangeX = 2.2f;  // X 기준
    [SerializeField] private float slamWindup = 0.35f;
    [SerializeField] private float slamActiveTime = 0.20f; // 히트프레임 대략 길이(이벤트 맞추면 짧아도 됨)
    [SerializeField] private float slamCooldown = 3.0f;
    [SerializeField] private float nextSlamTime = 0f;

    [Header("펀치(Punch)")]
    [SerializeField] private float punchRangeX = 1.2f;
    [SerializeField] private float punchWindup = 0.20f;
    [SerializeField] private float punchActiveTime = 0.25f;
    [SerializeField] private float punchStepDist = 0.25f; // 살짝 전진
    [SerializeField] private float punchCooldown = 1.0f;
    [SerializeField] private float nextPunchTime = 0f;

    // 같은 스킬 연속 완화
    private EnemySkill lastSkill = EnemySkill.None;

    [Header("# State")]
    public float chaseRange = 10f; //추격 시작 거리
    public float attackRange = 4f; // 공격 고려 거리
    public float moveSpeed = 2f;
    public float attackRecover = 1f;
    bool isAttacking = false;

    [Header("순찰 설정")]
    public float patrolRange = 10f;  //순찰 범위
    private Vector2 patrolTarget;   //순찰 목표 지정

    [Header("Patrol Tuning")]
    [SerializeField] float arriveDistance = 0.12f; // 목표 도착 허용 거리
    [SerializeField] float flipDeadzone = 0.05f; // 플립(시선 전환) 데드존
    [SerializeField] float blockedDebounce = 0.10f; // 막힘 판정 누적시간(초)
    float _blockedAccum = 0f;                        // 내부 누적용

    [Header("덜컹 방지(지면 스냅)")]
    [SerializeField] float groundSnapDist = 0.35f;  // 발 아래 레이 길이
    [SerializeField] float groundStickSpeed = 20f;    // 지면에 붙는 속도
    [SerializeField] float footSkin = 0.02f;  // 발바닥 여유
    float footOffsetY;

    [Header("스턱 가드(제자리 뛰기 방지)")]
    [SerializeField] float stuckCheckInterval = 0.5f;
    [SerializeField] float minProgressX = 0.03f;
    float stuckTimer, lastStuckX;

    [Header("# 바닥 & 벽 감지")]
    public LayerMask groundLayer;
    public float wallCheckDistance = 0.5f;
    public float groundCheckDistance = 1f;

    [Header("# 죽을 때 떨어뜨릴 골드")]
    [SerializeField] private GameObject goldPrefab;
    [SerializeField] private float tossForceMin = 3f;   // 최소 튀어오르는 힘
    [SerializeField] private float tossForceMax = 5f;   // 최대 튀어오르는 힘

    [Header("넉백 설정")]
    [SerializeField] private float knockbackTime = 0.3f;
    private float knockbackTimer = 0f;

    [Header("# Effects")]
    public GameObject shockFx;

    [Header("# 기타")]
    public PlayerHP playerHP;
    [SerializeField] private RectTransform healthBarCanvas;
    private Vector3 healthBarOriginalScale;
    private bool movingRight = true;     //방향 플래그
    public Collider2D[] attackColl;

    BigEnemyState currentState = BigEnemyState.Patrol;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();

        // 물리 이동이 보기에 더 부드럽게
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.freezeRotation = true;

        // 지면 스냅용 발바닥 오프셋
        footOffsetY = coll ? coll.bounds.extents.y + footSkin : 0.5f;
    }

    // 소환 초기화(풀에서 꺼낼 때 호출)
    public void ResetOnSpawn()
    {
        // 1) 코루틴/플래그 리셋
        StopAllCoroutines();
        isAttacking = false;
        currentState = BigEnemyState.Idle;

        // 2) 물리 리셋
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.Sleep();   // 내부 상태 초기화
        rb.WakeUp();

        // 3) 애니메이터 리셋
        animator.Rebind();
        animator.Update(0f);
        animator.SetBool("isRun", false);

        // 4) 기본 바라보는 방향으로 강제 세팅(이전 스폰의 flip 잔상 제거)
        SetFacing(true);

        // 5) 순찰 목표 미리 선정 후, 잠깐 Idle → Patrol
        SetNewPatrolTargetRandom();
        StartCoroutine(SpawnIdleThenPatrol());
    }

    IEnumerator SpawnIdleThenPatrol()
    {
        // 소환 직후 버벅임/튀는 현상 방지용 잠깐 멈춤
        animator.SetBool("isRun", false);
        rb.velocity = new Vector2(0f, rb.velocity.y);

        yield return new WaitForSeconds(0.5f);

        currentState = BigEnemyState.Patrol;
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
        StopAllCoroutines();
        foreach(Collider2D coll in attackColl)
            coll.enabled = false;
    }

    void Start()
    {
        //초기화
        player = PlayerManager.instance.playerHP.GetComponent<Transform>();
        playerHP = PlayerManager.instance.playerHP;

        healthBarOriginalScale = healthBarCanvas.localScale; //#. 체력바 플립 방지 코드
    }

    void Update()
    {
        //플레이어가 죽거나, 넉백 중일땐 동작 금지
        if (KnockbackStunTimer() || playerHP.isDead)
        {
            currentState = BigEnemyState.Idle;
            return;
        }

        //사망, 공격 중엔 AI 동작 금지!
        if (currentState == BigEnemyState.Die || isAttacking) return;

        CheckState();
    }

    void FixedUpdate()
    {
        if (playerHP.isDead)
        {
            currentState = BigEnemyState.Idle;
            return;
        }

        //사망, 공격 중엔 AI 동작 금지!
        if (currentState == BigEnemyState.Die || isAttacking) return;


        switch (currentState)
        {
            case BigEnemyState.Idle:
                Idle();
                break;
            case BigEnemyState.Patrol:
                Patrol();
                break;
            case BigEnemyState.Chase:
                ChasePlayer();
                break;
            case BigEnemyState.Attack:
                AttackPlayer();
                break;
            case BigEnemyState.Die:
                Die();
                break;
        }
    }

    //#. 상태 전환 로직
    void CheckState()
    {
        // 1)사망, 공격 중이면 아무 것도 하지 않음
        if (currentState == BigEnemyState.Die || isAttacking) return;

        // 2) 플레이어와의 거리 & 동일 층 여부 계산
        float distance = Vector2.Distance(transform.position, player.position); // x + y 거리 계산
        float distanceX = Mathf.Abs(transform.position.x - player.position.x); // x 거리 계산(공격만 사용)
        bool sameFloor = IsSameFloor();

        // 3) “추격 중”인데 층이 달라졌거나 범위 밖으로 나가면 → 즉시 Idle 전환
        if (currentState == BigEnemyState.Chase && (!sameFloor || distance > chaseRange))
        {
            currentState = BigEnemyState.Idle;
            StartCoroutine(IdleWait());
            return;
        }

        // 4) 공격 범위 & 동일 층 → Attack
        if (distanceX <= attackRange && sameFloor)
        {
            currentState = BigEnemyState.Attack;
            return;
        }

        // 5) 추격 범위 & 동일 층 → Chase
        if (distance <= chaseRange && sameFloor)
        {
            currentState = BigEnemyState.Chase;
            return;
        }
    }

    void Idle()
    {
        animator.SetBool("isRun", false);
        rb.velocity = new Vector2(0, rb.velocity.y);    // 멈춰서
    }

    //#. 랜덤 순찰
    void Patrol()
    {
        if (isAttacking) return;

        animator.SetBool("isRun", true);

        Vector2 cur = rb.position;
        float dx = patrolTarget.x - cur.x;
        float adx = Mathf.Abs(dx);

        // 1) X 도착 판정
        if (adx <= arriveDistance)
        {
            Vector2 final = ComputeGroundSnappedPosition(patrolTarget.x, cur.y);
            rb.MovePosition(final);

            animator.SetBool("isRun", false);
            currentState = BigEnemyState.Idle;

            StartCoroutine(IdleWait());
            _blockedAccum = 0f;
            StuckReset();
            return;
        }

        // 2) 플립 데드존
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
                animator.SetBool("isRun", false);
                currentState = BigEnemyState.Idle;
                StartCoroutine(WaitAndTurn());
                _blockedAccum = 0f;
                StuckReset();
                return;
            }
        }
        else _blockedAccum = 0f;

        // 4) 수평 이동 + 지면 스냅
        float nextX = Mathf.MoveTowards(cur.x, patrolTarget.x, moveSpeed * Time.fixedDeltaTime);
        Vector2 next = ComputeGroundSnappedPosition(nextX, cur.y);
        rb.MovePosition(next);

        // 5) 스턱 가드
        StuckGuard();
    }

    Vector2 ComputeGroundSnappedPosition(float nextX, float curY)
    {
        Vector2 origin = new Vector2(nextX, curY + 0.1f);
        var hit = Physics2D.Raycast(origin, Vector2.down, groundSnapDist, groundLayer);
        if (hit.collider != null && rb.velocity.y <= 0.01f)
        {
            float targetY = hit.point.y + footOffsetY;
            float newY = Mathf.MoveTowards(curY, targetY, groundStickSpeed * Time.fixedDeltaTime);
            return new Vector2(nextX, newY);
        }
        return new Vector2(nextX, curY);
    }

    void StuckGuard()
    {
        stuckTimer += Time.fixedDeltaTime;
        if (stuckTimer < stuckCheckInterval) return;

        float curX = rb.position.x;
        float progressed = Mathf.Abs(curX - lastStuckX);

        if (animator.GetBool("isRun") && progressed < minProgressX)
        {
            animator.SetBool("isRun", false);
            currentState = BigEnemyState.Idle;
            StartCoroutine(WaitAndTurn());
            _blockedAccum = 0f;
        }

        StuckReset();
    }
    void StuckReset()
    {
        stuckTimer = 0f;
        lastStuckX = rb.position.x;
    }

    //#. 플레이어 추격
    void ChasePlayer()
    {
        if (isAttacking) return; //#. 공격중엔 추격 금지

        //#. 계속 추격
        animator.SetBool("isRun", true);
        //#. 플레이어 방향 알기!
        Vector2 direction = (player.position - transform.position).normalized;

        rb.velocity = new Vector2(direction.x * moveSpeed, rb.velocity.y);

        //#. 플레이어에 따라 바라보는 시선도 전환
        if (direction.x > 0 && !movingRight) Flip();
        else if (direction.x < 0 && movingRight) Flip();
    }


    //#. 공격
    void AttackPlayer()
    {
        if (!isAttacking)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        rb.velocity = new Vector2(0, rb.velocity.y);
        animator.SetBool("isRun", false);

        int loop = Random.Range(1, 3); // 1~3연타
        for (int i = 0; i < loop; i++)
        {
            if (playerHP.isDead) break;

            float dist = Vector2.Distance(transform.position, player.position);
            float distX = Mathf.Abs(transform.position.x - player.position.x);
            bool same = IsSameFloor();

            EnemySkill skill = ChooseSkill(dist, distX, same);
            if (skill == EnemySkill.None)
            {
                // 후보가 없으면 추격으로 전환
                currentState = BigEnemyState.Chase;
                break;
            }

            // 시전
            yield return StartCoroutine(ExecuteSkill(skill));

            // 템포 조절
            yield return new WaitForSeconds(Random.Range(2f, 4f));
            //yield return new WaitForSeconds(Random.Range(0.12f, 0.28f));
        }

        isAttacking = false;
        currentState = BigEnemyState.Chase;
    }

    EnemySkill ChooseSkill(float dist, float distX, bool sameFloor)
    {
        if (requireSameFloor && !sameFloor) return EnemySkill.None;

        var cands = new List<EnemySkill>(3);

        if (Time.time >= nextPunchTime && distX <= punchRangeX)
            cands.Add(EnemySkill.Punch);

        if (Time.time >= nextDashTime && dist >= dashMinRange && dist <= dashMaxRange)
            cands.Add(EnemySkill.Dash);

        if (Time.time >= nextSlamTime && distX <= slamRangeX)
            cands.Add(EnemySkill.GroundSlam);

        if (cands.Count == 0) return EnemySkill.None;

        int idx = Random.Range(0, cands.Count);
        var pick = cands[idx];
        if (pick == lastSkill && cands.Count > 1)
            pick = cands[(idx + 1) % cands.Count];

        lastSkill = pick;
        return pick;
    }

    IEnumerator ExecuteSkill(EnemySkill skill)
    {
        // 시전 직전 살짝 조준
        yield return StartCoroutine(FaceToPlayerFor(reaimYawTime));

        switch (skill)
        {
            case EnemySkill.Dash:
                yield return StartCoroutine(CoDash());
                nextDashTime = Time.time + dashCooldown;
                break;
            case EnemySkill.GroundSlam:
                yield return StartCoroutine(CoSlam());
                nextSlamTime = Time.time + slamCooldown;
                break;
            case EnemySkill.Punch:
                yield return StartCoroutine(CoPunch());
                nextPunchTime = Time.time + punchCooldown;
                break;
        }
    }

    //#. 대쉬
    IEnumerator CoDash()
    {
        // 준비
        animator.SetTrigger("DashReady");
        float t = 0f;
        while (t < dashWindup)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            t += Time.deltaTime;
            yield return null;
        }

        // 돌진 시작 (히트박스는 애니 이벤트)
        animator.SetTrigger("isDash");
        float dir = movingRight ? 1f : -1f;
        float time = 0f;
        while (time < dashTime)
        {
            rb.velocity = new Vector2(dir * dashSpeed, rb.velocity.y);

            time += Time.deltaTime;
            yield return null;
        }

        rb.velocity = new Vector2(0f, rb.velocity.y);
    }

    //#. 지면강타
    IEnumerator CoSlam()
    {
        // 준비
        animator.SetTrigger("SlamReady");
        float t = 0f;
        while (t < slamWindup)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            t += Time.deltaTime;
            yield return null;
        }

        // 강타 (히트박스/카메라쉐이크 등은 이벤트에서)
        animator.SetTrigger("isSlam");
        PlayerManager.instance.shakeCamera.OnShakeCamera(0.25f, 1f);
        yield return new WaitForSeconds(slamActiveTime);
    }

    //#. 펀치
    IEnumerator CoPunch()
    {
        // 준비
        animator.SetTrigger("PunchReady");
        float t = 0f;
        while (t < punchWindup)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            t += Time.deltaTime;
            yield return null;
        }

        // 짧은 전진 + 펀치
        animator.SetTrigger("isPunch");
        float dir = movingRight ? 1f : -1f;
        rb.MovePosition(rb.position + new Vector2(dir * punchStepDist, 0f));

        yield return new WaitForSeconds(punchActiveTime);
    }

    IEnumerator FaceToPlayerFor(float seconds)
    {
        float end = Time.time + seconds;
        while (Time.time < end)
        {
            if (player.position.x > transform.position.x && !movingRight) Flip();
            else if (player.position.x < transform.position.x && movingRight) Flip();
            yield return null;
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

    public void ObstacleKnockback(Vector2 forceSource)
    {
        // 2) 즉시 넉백 물리 이동
        rb.velocity = Vector2.zero;
        rb.AddForce(forceSource, ForceMode2D.Impulse);

        // 3) 히트 애니메이션
        animator.SetTrigger("isHit");
    }

    //#. 플레이어와 적이 같은 층인지 판단
    bool IsSameFloor()
    {
        RaycastHit2D playerHit = Physics2D.Raycast(player.position, Vector2.down, 5f, groundLayer);
        RaycastHit2D enemyHIt = Physics2D.Raycast(transform.position, Vector2.down, 5f, groundLayer);

        Debug.DrawRay(player.position, Vector2.down * 5f, Color.cyan);
        Debug.DrawRay(transform.position, Vector2.down * 5f, Color.magenta);

        //#. 플레이어, 적이 땅이 인식이 될때 높이 차이를 구해 같은 층인지 판단
        if (playerHit.collider != null && enemyHIt.collider != null)
        {
            float yDiff = Mathf.Abs(playerHit.point.y - enemyHIt.point.y);
            return yDiff <= 0.01f;
        }

        return false;
    }

    //#. 목표에 도달하여 숨고를때
    IEnumerator IdleWait()
    {
        SetNewPatrolTargetRandom();                 //새로운 랜덤 순찰 목표
        yield return new WaitForSeconds(Random.Range(1f, 2f));   //숨 고르기
        currentState = BigEnemyState.Patrol;
    }

    //#. 벽 or 낭떠러지 만났을때
    IEnumerator WaitAndTurn()
    {
        yield return new WaitForSeconds(1f);  //숨 고르기
        Flip();
        SetNewPatrolTargetDirectional();    //반대 방향으로 순찰
        currentState = BigEnemyState.Patrol;
    }

    //#. 벽 & 바닥 체크 통합
    bool IsBlocked()
    {
        Vector2 wallDir = movingRight ? Vector2.right : Vector2.left;
        Vector2 groundOffset = movingRight ? Vector2.right : Vector2.left; // 낭떠러지 검사 길이
        Vector2 groundOrigin = (Vector2)transform.position + (groundOffset * 1.2f);

        RaycastHit2D wallHit = Physics2D.Raycast(transform.position, wallDir, wallCheckDistance, groundLayer);
        RaycastHit2D groundHit = Physics2D.Raycast(groundOrigin, Vector2.down, groundCheckDistance, groundLayer);

        Debug.DrawRay(transform.position, wallDir * wallCheckDistance, Color.red);
        Debug.DrawRay(groundOrigin, Vector2.down * groundCheckDistance, Color.green);

        return wallHit.collider != null || groundHit.collider == null;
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

    //#. 방향 고정해서 목표 생성 (벽/낭떠러지 만났을 때)
    void SetNewPatrolTargetDirectional()
    {
        const float minDistance = 4f;
        // 현재 반전된 movingRight 값만 사용
        float sign = movingRight ? 1f : -1f;
        float offset = Random.Range(minDistance, patrolRange) * sign;
        patrolTarget = new Vector2(transform.position.x + offset, transform.position.y);
    }

    //#. 스턴 처리
    public void ApplyKnockback(float stunTime, bool playShockFx = false)
    {
        // 1) 스턴 타이머 초기화
        if (stunTime <= 0f) return;

        // 1) "연장만" 허용 (더 짧으면 무시)
        if (stunTime > knockbackTimer)
            knockbackTimer = stunTime;
        currentState = BigEnemyState.Idle;

        // 2) 히트 애니메이션
        animator.SetTrigger("isHit");

        if (playShockFx && shockFx)
        {
            shockFx.SetActive(true);
        }
    }


    // 넉백 타이머 업데이트마다 마지막 피격 받았을 때의 타임을 갱신
    bool KnockbackStunTimer()
    {
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            currentState = BigEnemyState.Idle;
            return true;
        }

        return false;
    }


    //#. 죽음 보상 오브젝트 생성 
    public void DieObjects()
    {
        //#. 골드
        int goldCount = Random.Range(10, 15);
        for (int i = 0; i < goldCount; i++)
        {
            float angle = Random.Range(75f, 105f) * Mathf.Deg2Rad;
            float force = Random.Range(tossForceMin, tossForceMax);
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            // 풀에서 꺼내고 위치·힘 설정
            PlayerManager.instance.objectPooler.GoldSpawn(transform.position, dir * force);
        }

        //#. 포션 
        bool postionPercent = Random.value <= 0.2;//#. 확률 20%
        if (postionPercent)
        {
            float angle = Random.Range(75f, 105f) * Mathf.Deg2Rad;
            float force = Random.Range(tossForceMin, tossForceMax);
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            // 풀에서 꺼내고 위치·힘 설정
            PlayerManager.instance.objectPooler.PostionSpawn(transform.position, dir * force);
        }
    }

    //#. 죽음
    public void Die()
    {
        currentState = BigEnemyState.Die;
        rb.velocity = Vector2.zero;
        StopAllCoroutines();
    }
    
}