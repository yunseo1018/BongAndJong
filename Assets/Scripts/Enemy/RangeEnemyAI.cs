using System.Collections;
using System.Security.Cryptography;
using UnityEngine;

public enum EnemyLongState
{
    Idle,
    Patrol,
    Chase,
    Attack,
    Die
}

public class RangeEnemyAI : MonoBehaviour
{
    [Header("플레이어 추적 관련")]
    public Transform player;
    public float chaseRange = 5f;   //추적 시작 거리
    public float speed = 2f;

    [Header("순찰 설정")]
    public float patrolRange = 10f;  //순찰 범위
    private Vector2 patrolTarget;   //순찰 목표 지정

    [Header("바닥 & 벽 감지")]
    public LayerMask groundLayer;
    public float wallCheckDistance = 0.5f;
    public float groundCheckDistance = 1f;

    [Header("References")]
    public LineRenderer laser;                // 시각 피드백용 레이저
    public GameObject projectilePrefab;       // 발사할 총알 프리팹

    [Header("원거리 공격 설정")]
    public float maxDetectRange = 4f;   // 플레이어가 이 거리 내에 있어야 장전 시작
    public float minDetectRange = 2f;
    public float chargeTime = 2f;       // 레이저 충전 시간
    public float chargeTimer = 0f;
    public float projectileRange = 8f;  // 총알 사거리
    public float projectileSpeed = 10f; // 총알 속도
    public float cooldownTime = 3f;     // 발사 후 재시전 대기시간
    public LayerMask targetLayer;       // 플레이어 레이어만 검사
    public Transform laserPosition;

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

    [Header("장전 레이저 넓이")]
    public float startWidth = 0.5f;
    public float endWidth = 0.2f;

    [Header("넉백 설정")]
    [SerializeField] private float knockbackPower = 0.2f;
    [SerializeField] private float knockbackTime = 0.3f;
    private float knockbackTimer = 0f;

    [Header("죽을 때 떨어뜨릴 골드")]
    [SerializeField] private GameObject goldPrefab;
    [SerializeField] private float tossForceMin = 3f;   // 최소 튀어오르는 힘
    [SerializeField] private float tossForceMax = 5f;   // 최대 튀어오르는 힘

    [Header("# Effects")]
    public GameObject shockFx;

    [Header("나머지")]
    public PlayerHP playerHP;
    [SerializeField] private RectTransform healthBarCanvas;

    private Vector3 healthBarOriginalScale;
    private bool movingRight = true;     //방향 플래그
    bool _idleWaiting = false;

    //#. 어택 관련
    private bool isAttacking = false; // 장전 중
    private bool isCooldown = false; // 공격 쿨타임
    private bool hasFired = false;  // 한 사이클에 한 번만 총알 발사
    private int fireDirection;      // 장전 시작 시 계산해 고정할 방향(±1)

    Animator animator;
    Rigidbody2D rb;
    Collider2D coll;

    private EnemyLongState currentState = EnemyLongState.Patrol;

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

        //#. 레이저 초기설정
        laser.positionCount = 2;
        laser.enabled = false;
    }

    // 소환 초기화(풀에서 꺼낼 때 호출)
    public void ResetOnSpawn()
    {
        // 1) 코루틴/플래그 리셋
        StopAllCoroutines();
        isAttacking = false;
        knockbackTimer = 0f;
        _idleWaiting = false;
        currentState = EnemyLongState.Idle;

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

        currentState = EnemyLongState.Patrol;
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
        currentState = EnemyLongState.Idle;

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
            animator.ResetTrigger("Atack");
            animator.ResetTrigger("isHit");
            animator.SetBool("isWalking", false);

            // 바로 비활성화 직전에 강제로 원점 재평가하고 싶다면(선택):
            // animator.Rebind();
            // animator.Update(0f);
        }

        // 5) 히트 콜라이더/기타 이펙트 끄기 (이벤트 누락 대비 - 있으면)
        // 예: if (weaponHitbox) weaponHitbox.enabled = false;

    }

    void Update()
    {
        //플레이어가 죽거나, 넉백 중일땐 동작 금지
        if (KnockbackStunTimer() || playerHP.isDead)
        {
            currentState = EnemyLongState.Idle;
            return;
        }

        if (currentState == EnemyLongState.Die) return;

        CheckState();
    }

    void FixedUpdate()
    {
        switch (currentState)
        {
            case EnemyLongState.Idle:
                Idle();
                break;
            case EnemyLongState.Patrol:
                Patrol();
                break;
            case EnemyLongState.Chase:
                ChasePlayer();
                break;
            case EnemyLongState.Attack:
                break;
            case EnemyLongState.Die:
                Die();
                break;
        }
    }

    //#. 상태 전환 로직
    void CheckState()
    {
        // 1)사망, 공격 중이면 아무 것도 하지 않음
        if (currentState == EnemyLongState.Die || isAttacking) return;

        // 2) 플레이어와의 거리 & 동일 층 여부 계산
        float distance = Vector2.Distance(transform.position, player.position);
        bool sameFloor = IsSameFloor();

        // 3) “추격 중”인데 층이 달라졌거나 범위 밖으로 나가면 → 즉시 Idle 전환
        if (currentState == EnemyLongState.Chase && (!sameFloor || distance > chaseRange))
        {
            currentState = EnemyLongState.Idle;
            StartCoroutine(IdleWait());
            return;
        }

        // 4) 공격 범위 & 동일 층 → Attack
        if (IsPlayerInSight() && sameFloor && !isAttacking && !isCooldown)
        {
            currentState = EnemyLongState.Attack;
            StartCoroutine(RangedAttackSequence());
            return;
        }

        // 5) 추격 범위 & 동일 층 → Chase
        if (distance <= chaseRange && sameFloor && !isCooldown)
        {
            currentState = EnemyLongState.Chase; 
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
            currentState = EnemyLongState.Idle;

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
                currentState = EnemyLongState.Idle;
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
            currentState = EnemyLongState.Idle;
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
        else if (direction.x < 0 && movingRight) Flip();
    }

    //#. 공격 루틴
    IEnumerator RangedAttackSequence()
    {
        // 1) 공격 시퀀스 시작
        isAttacking = true;
        hasFired = false;
        chargeTimer = 0f;
        //laser.enabled = true;
        rb.velocity = Vector2.zero;
        animator.SetBool("isWalking", false);
        
        // 한 사이클당 방향 고정
        fireDirection = (player.position.x > transform.position.x) ? 1 : -1;

        // 2) 최소 사격 거리 확보, 랜덤 방향으로만 뒤로 물러나기
        float curDist = Vector2.Distance(transform.position, player.position);
        if(curDist < minDetectRange)
        {
            // 랜덤 후퇴 방향
            int dir = Random.value > 0.5f ? 1 : -1;

            // 벽, 낭떠러지에 가까우면 후퇴안하고 바로 사격
            if (IsBlockedInDir(dir))
            {
                animator.SetBool("isWalking", false);
            }
            else
            {
                // 목표 위치: 현재 위치에서 x축으로만 minDetectRange 만큼 이동
                Vector2 targetPos = new Vector2(transform.position.x + dir * minDetectRange, transform.position.y);

                animator.SetBool("isWalking", true);

                // 후퇴 중에는 항상 후퇴 방향 바라보기
                if (dir > 0 && !movingRight) Flip();
                if (dir < 0 && movingRight) Flip();

                // 목표점 도달할 때까지 매 프레임 이동 + 이동하다가 벽을 만나면 멈추고 사격
                while (Vector2.Distance(transform.position, targetPos) > 0.01f && !IsBlockedInDir(dir))
                {
                    // 넉백 당하면 즉시 후퇴 취소하고 공격, 달리기 중지
                    if (IsStunned())
                    {
                        laser.enabled = false;
                        isAttacking = false;
                        currentState = EnemyLongState.Idle;
                        animator.SetBool("isWalking", false);
                        StartCoroutine(IdleWait());
                        yield break;
                    }
                    
                    transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
                    yield return null;   // ← 반드시 매 반복마다 대기
                }

                //transform.position = targetPos;
                //이걸 사용하면 목표까지 남은 0.01을 가는거고 없으면 목표 지점까지 0.01 모자른것!
                animator.SetBool("isWalking", false);
            }
        }

        // 3) 후퇴 완료 후, 다시 플레이어 바라보기
        bool faceRight = player.position.x > transform.position.x;
        if (faceRight && !movingRight) Flip();
        else if (!faceRight && movingRight) Flip();

        //사격 방향 고정 & origin 갱신(초기화)
        fireDirection = faceRight ? 1 : -1;
        Vector3 origin = laserPosition.position;
        laser.enabled = true;

        animator.SetTrigger("AtackReady");
        // 4) 2초간 장전 (레이저 이징)
        while (chargeTimer <= chargeTime)
        {

            //#. 넉백을 당했을땐 공격 취소
            if (IsStunned())
            {
                laser.enabled = false;
                isAttacking = false;
                currentState = EnemyLongState.Idle;
                StartCoroutine(IdleWait());
                yield break;
            }

            chargeTimer += Time.deltaTime;
            float rawT = Mathf.Clamp01(chargeTimer / chargeTime);

            // 레이저 폭 이징(ease-in)
            float shrinkFinish = chargeTime - 0.2f;
            float t = Mathf.Clamp01(chargeTimer / shrinkFinish);
            float w = Mathf.Lerp(startWidth, endWidth, t * t);
            laser.startWidth = laser.endWidth = w;

            // 알파 고정
            Color c = Color.red; 
            c.a = 0.6f;
            laser.startColor = laser.endColor = c;

            // 레이저 그리기
            Vector3 endPos = origin + Vector3.right * fireDirection * projectileRange;
            laser.SetPosition(0, origin);
            laser.SetPosition(1, endPos);

            yield return null;
        }

        animator.SetTrigger("Atack");
        SoundManager.instance.SoundPlayer(SoundType.RangeEnemyFire);

        // 5) 총알 발사
        if (!hasFired)
        {
            hasFired = true;

            // 총알 반납 시간
            float lifeTime = projectileRange / projectileSpeed;

            // 풀에서 꺼내서 발사
            PlayerManager.instance.bulletPooler.SpawnBullet(origin, fireDirection, projectileSpeed, lifeTime);

            // 레이저 끄기 & 쿨타임 시작
            laser.enabled = false;
            isAttacking = false;
            isCooldown = true;
            hasFired = true; //한번만 발사
        }

        // 6) 발사 후 쿨타임 시간에 맞게 IDle(쉼)
        currentState = EnemyLongState.Idle;
        yield return new WaitForSeconds(cooldownTime);
        isCooldown = false;
        
        // 7) 총알 쿨타임이 끝나야 순찰 시작!
        currentState = EnemyLongState.Patrol;
        SetNewPatrolTargetRandom();

        // 8) Attack 시퀀스 완전 종료
        isAttacking = false;
    }
    

    //#. 죽음
    public void Die()
    {
        currentState = EnemyLongState.Die;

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

    // ▶ 플레이어가 수평 Raycast 검사에 걸리면 true
    bool IsPlayerInSight()
    {
        int dir = movingRight ? 1 : -1;
        Vector2 origin = transform.position;
        Vector2 rayDir = Vector2.right * dir;

        RaycastHit2D hit = Physics2D.Raycast(origin, rayDir, maxDetectRange, targetLayer);
        Debug.DrawRay(origin, rayDir * maxDetectRange, hit.collider != null ? Color.red : Color.gray);
        return hit.collider != null && hit.collider.CompareTag("Player");
    }

    //#. 공격할 때 벽 & 바닥 체크
    bool IsBlockedInDir(int dir)
    {
        Vector2 wallDir = dir > 0 ? Vector2.right : Vector2.left;
        Vector2 groundOrigin = (Vector2)transform.position + wallDir;
        
        // 벽 체크
        RaycastHit2D wallHit = Physics2D.Raycast(transform.position, wallDir, wallCheckDistance, groundLayer);
        // 낭떠러지 체크
        RaycastHit2D groundHit = Physics2D.Raycast(groundOrigin, Vector2.down, groundCheckDistance, groundLayer);

        Debug.DrawRay(transform.position, wallDir * wallCheckDistance, Color.red);
        Debug.DrawRay(groundOrigin, Vector2.down * groundCheckDistance, Color.green);

        return wallHit.collider != null || groundHit.collider == null;
    }

    //#. 순찰할 때벽 & 바닥 체크 통합
    bool IsBlocked()
    {
        Vector2 wallDir = movingRight ? Vector2.right : Vector2.left;
        Vector2 groundOffset = movingRight ? Vector2.right: Vector2.left; // 낭떠러지 검사 길이
        Vector2 groundOrigin = (Vector2)transform.position + (groundOffset * 1.2f);

        RaycastHit2D wallHit = Physics2D.Raycast(transform.position, wallDir, wallCheckDistance, groundLayer);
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
        if (playerHit.collider != null && enemyHIt.collider != null)
        {
            float yDiff = Mathf.Abs(playerHit.point.y - enemyHIt.point.y);
            return yDiff <= 0.1f;
        }

        return false;
    }

    //#. 벽 or 낭떠러지 만났을때
    IEnumerator WaitAndTurn()
    {
        yield return new WaitForSeconds(0.5f);  //숨 고르기
        Flip();
        SetNewPatrolTargetDirectional();    //반대 방향으로 순찰
        currentState = EnemyLongState.Patrol;
    }

    //#. 목표에 도달하여 숨고를때
    IEnumerator IdleWait()
    {
        _idleWaiting = true;

        SetNewPatrolTargetRandom();                 //새로운 랜덤 순찰 목표
        yield return new WaitForSeconds(Random.Range(1f, 2f));   //숨 고르기
        currentState = EnemyLongState.Patrol;

        _idleWaiting = false;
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

    //#. 넉백 처리
    public void ApplyKnockback(Vector2 forceSource, float stunTime, bool playShockFx = false)
    {
        // 1) 스턴 타이머 초기화
        knockbackTime = stunTime;
        knockbackTimer = knockbackTime;
        currentState = EnemyLongState.Idle;

        float extraKnockback = RuntimeStatsAggregator.instance.stats.add.knockback;
        float finalKnockback = knockbackPower + extraKnockback;

        /*#. 넉백 당할 때 플레이어 쪽으로 바라보게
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
        currentState = EnemyLongState.Idle;

        // 2) 속도 멈춤
        rb.velocity = Vector2.zero;

        // 3) 히트 애니메이션
        animator.SetTrigger("isHit");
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

    // 넉백 타이머 업데이트마다 마지막 피격 받았을 때의 타임을 갱신
    bool KnockbackStunTimer()
    {
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            currentState = EnemyLongState.Idle;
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
