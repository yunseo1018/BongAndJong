using System.Collections;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class Player : MonoBehaviour
{
    [HideInInspector] public PlayerSkill playerSkill;
    [HideInInspector] public ParryingSkill parryingLogic;
    [HideInInspector] public SpriteRenderer spriteRenderer;
    [HideInInspector] public Rigidbody2D rigid;
    PlayerHP playerHP;
    Animator animator;
        
    [Header("플레이어 속성")]
    public float baseSpeed = 5f;
    public float jumpPower;
    public int jumpCount = 0;

    [Header("점프 디테일")]
    [SerializeField] private float fallMultiplier = 2.5f; //기본 점프 낙하 
    [SerializeField] private float dropFallMultiplier = 2.5f; //플랫폼 낙하
    [SerializeField] private float maxFallSpeed = -10f; //최대 낙하 속도 제한

    //#. 체크 함수들
    private bool canJump = true;
    private bool isDroping = false;
    private bool checkGroundBlocked = false;
    private bool isGround = false;
    public bool hasDoubleJumped { get; private set; } = false;

    [Header("Ground Detection(땅 탐지)")]
    [SerializeField] private float groundCheckBlockTime = 0.2f;
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private Transform groundCheackPoint;
    [SerializeField] private LayerMask groundLayerMask;
    [SerializeField] private string[] groundTags = { "Ground", "Floor" };

    [Header("Platform Drop(플랫폼 통과)")]
    [SerializeField] private float dropDuration = 0.5f;
    [SerializeField] private LayerMask platformLayer;
    [HideInInspector] public int originalLayer;

    [Header("넉백 설정")]
    [SerializeField] private float knockbackPower = 0.2f;
    [SerializeField] private float knockbackTime = 0.5f;
    private bool isknockback = false;

    void Awake()
    {
        playerSkill = GetComponent<PlayerSkill>();
        playerHP = GetComponent<PlayerHP>();
        rigid = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        parryingLogic = GetComponentInChildren<ParryingSkill>();

        //#. 레이어 초기화
        originalLayer = gameObject.layer;
    }

    void Update()
    {
        //#.플레이어가 죽었을때 동작 금지
        if (playerHP.isDead)
        {
            //#. 플레이어 사망
            spriteRenderer.color = new Color(1f, 0.3632075f, 0.3632075f, 1f);
            rigid.velocity = Vector2.zero;
            return;
        }

        //#. 중력은 항상 적용
        ApplyFallGravity();

        //#.착지 체크·회전 고정도 항상
        FixedRotation();
        CheckGround();  

        if (isknockback) return; //#. 넉백 중이면 리턴

        bool isFinal = PlayerManager.instance.isFinalScene;
        bool isInven = InventoryUI.instance.isInventory;
        bool isEsc = InventoryUI.instance.isEsc;

        if (isFinal) return; // 파이널 컷신중일때 동작 금지

        // #. 스킬 사용중이거나, 인벤토리 창 열었을때, x속도 초기화 및 애니메이션 => Idle
        // #. 바닥에서 공격할땐 속도 멈추기
        if (!playerSkill.useSkill || !playerSkill.parryingUse  || !playerSkill.synergyUse || isInven || isEsc)
        {
            // #. 공중에서 공격할땐 기본 속도
            if (!canJump || !isGround) { Move(); return; }

            rigid.velocity = new Vector2(0, rigid.velocity.y);
            animator.SetBool("isRun", false);
            return;
        }
        else
        {
            //#. 스킬 사용중이 아니거나, 인벤토리, ESC 창 닫혀있을때만 행동
            Move();

            if (Input.GetKeyDown(KeyCode.Space) && canJump)
            {
                Jump();
            }
        }

        //#. 플랙폼 통과할때 C + DownArrow 조건 추가하고 싶을때 사용
        //bool drop = false;
        //if(Input.GetKey(KeyCode.C))
        //    drop = true;
        //else if (Input.GetKeyUp(KeyCode.C))
        //    drop = false;

        //#. 다운키 눌렀을 떄 플랫폼 통과
        if (Input.GetKeyDown(KeyCode.DownArrow) && !isDroping)
        {
            TryDropThroughPlatform();
        }
    }

    //#. 좌우 이동
    void Move()
    {
        //#. 바라보는 방향
        float dirValue = 0f;
        
        //#. 이동 방향
        float moveValue = Input.GetAxisRaw("Horizontal");

        float moveMul = RuntimeStatsAggregator.instance?.stats.mul.moveSpeed ?? 1f;
        float finalSpeed = baseSpeed * moveMul;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            dirValue = -1f;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            dirValue = 1f;
        }

        if(moveValue != 0 && playerSkill.useSkill)
        {
            //#. localScale.x 로 방향 전환
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Sign(dirValue);
            transform.localScale = scale;
        }

        rigid.velocity = new Vector2(moveValue * finalSpeed, rigid.velocity.y);
        animator.SetBool("isRun", moveValue != 0f);
        animator.SetFloat("MoveSpeed", moveMul);
    }


    //#. 점프
    public void Jump()
    {
        if (!canJump && jumpCount != 0) return;

        jumpCount++;
        rigid.velocity = new Vector2(rigid.velocity.x, jumpPower);
        canJump = false;
        hasDoubleJumped = false;

        SoundManager.instance.SoundPlayer(SoundType.PlayerJump);
        animator.SetBool("isJump", true);
        animator.SetTrigger("isCancelJump");

        StartCoroutine(BlockGroundCheckTempoRarily());
    }

    public bool TryRhythmDoubleJump()
    {
        if (isGround) return false;        // 바닥이면 불가
        if (canJump) return false;         // 아직 1단을 안 쐈다면(= canJump true) 불가
        if (hasDoubleJumped) return false; // 이미 더블 사용했으면 불가
        if (jumpCount != 1) return false;

        jumpCount++;
        // 더블점프 실행
        rigid.velocity = new Vector2(rigid.velocity.x, jumpPower * 0.9f);
        hasDoubleJumped = true;
        SoundManager.instance.SoundPlayer(SoundType.Drum);

        // 애니메이션/이펙트 원하는 트리거가 있으면 추가
        animator.SetBool("isJump", true);
        animator.SetTrigger("isCancelJump");

        return true;
    }

    //#. 중력 가속 디테일
    void ApplyFallGravity()
    {
        if (InventoryUI.instance.isScene) { return; } //씬 교체될때는 중력 금지

        Vector2 velocity = rigid.velocity;

        //#. 플랫폼 낙하
        if (isDroping)
        {
            velocity.y += Physics2D.gravity.y * (dropFallMultiplier - 1) * Time.deltaTime;
        }
        else// if (velocity.y < 0f)전체 점프중력 통일할지 내려올때만 할지 고민중! //#. 점프 낙하
        {
            velocity.y += Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }

        //#. 최대 낙하 속도 제한(너무 빨라지지 않도록)
        if(velocity.y < maxFallSpeed)
        {
            velocity.y = maxFallSpeed;
        }

        rigid.velocity = velocity;
    }

    //#. 플레이어 뒤집어지는거 방지 코드
    void FixedRotation()
    {
        transform.rotation = Quaternion.identity;
    }

    //#. 땅 착지 인식 레이더
    void CheckGround()
    {
        //#. BlockGroundCheckTempoRarily 시간 기다리고 시작
        if (checkGroundBlocked) return;

        RaycastHit2D hit = Physics2D.Raycast(groundCheackPoint.position, Vector2.down, groundCheckDistance, groundLayerMask);
        Debug.DrawRay(groundCheackPoint.position, Vector2.down * 0.1f, Color.green);

        //#. 땅
        if(hit.collider != null)
        {
            //#. 땅에 닿으면 플랫폼 Drop 애니메이션 false
            animator.SetBool("isLanding", true);

            //#. hit.normal.y :표면의 방향을 의미
            // y값이 1에 가까우면 "수직 위쪽", 0이면 "벽", -1이면 "천장" -> 따라서 > 0.7은 수평에 가까운 평평한 바닥이라는 의미
            bool isLandingSurface = hit.normal.y > 0.7f;

            //#. 현재 y속도(=수직 속도)가 0보다 작거나 같으면 ->아래로 낙하 중
            bool isFalling = rigid.velocity.y <= 0f;

            if(isLandingSurface && isFalling)
            {
                //#. 태그가 Ground, Floor인지 확인
                foreach ( var tag in groundTags)
                {
                    if (hit.collider.CompareTag(tag))
                    {
                        jumpCount = 0;
                        canJump = true;
                        isGround = true; //#. 땅인지 판단
                        hasDoubleJumped = false;
                        isDroping = false;   
                        PlayerManager.instance.isSpawn = false;
                        animator.SetBool("isJump", false);
                        return;               
                    }
                }
            }
        }
        else
        {
            //#. 공중
            isGround = false;

            //#. 낙하 
            if (rigid.velocity.y < -4f && canJump && !isDroping && !PlayerManager.instance.isSpawn)
            {
                animator.SetBool("isLanding", false);
                animator.SetTrigger("isDroping");
            }
        }
    }

    //#. 플랫폼 통과
    void TryDropThroughPlatform()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1f, platformLayer);
        Debug.DrawRay(transform.position, Vector2.down * 1f, Color.red, 1f);

        if(hit.collider != null && hit.collider.CompareTag("Floor"))
        {
            //#. 플랫폼 통과할때 Drop 애니메이션 true
            animator.SetBool("isLanding", false);
            animator.SetTrigger("isDroping");
            StartCoroutine(DropThrough());
        }
    }

    //#. 레이어 교체하면서 충돌 무시
    //#. 플랫폼 통과
    IEnumerator DropThrough()
    {
        StartCoroutine(BlockGroundCheckTempoRarily());
        isDroping = true;
        gameObject.layer = LayerMask.NameToLayer("PlatformDrop");
        yield return new WaitForSeconds(dropDuration);
        gameObject.layer = originalLayer;
        //isDroping = false;
    }

    //#. 예) 점프 후 올라가는 중에 땅에 스치듯 닿아도 착지로 오인하기 않기 위한 코드
    //#. 점프하고 groundCheckBlockTime 시간 블락 이후 Raycast 쏘기 가능
    IEnumerator BlockGroundCheckTempoRarily()
    {
        checkGroundBlocked = true;
        yield return new WaitForSeconds(groundCheckBlockTime);
        checkGroundBlocked = false;
    }

    //#. 넉백 호출
    public void ApplyKnockback(Vector2 hitSource)
    {
        StartCoroutine(KnockbackRoutine(hitSource));
    }

    //#. 플레이어 넉백 루틴
    IEnumerator KnockbackRoutine(Vector2 hitSource)
    {
        if (parryingLogic.isParryingSuccess) yield break;

        SoundManager.instance.SoundPlayer(SoundType.PlayerHit);

        rigid.velocity = Vector2.zero;
        isknockback = true;

        //#. 색상 설정
        spriteRenderer.color = new Color(1f, 0.3632075f, 0.3632075f, 1f);

        //#. 넉백 방향 설정
        int dir = transform.position.x - hitSource.x > 0 ? 1 : -1;
        //#. 고민중! AddForce 할지 MovePosition 할지 
        rigid.AddForce(new Vector2(dir * knockbackPower, 2f), ForceMode2D.Impulse);
        //Vector2 target = rigid.position + new Vector2(dir * knockbackPower, 0f);
        //rigid.MovePosition(target);

        yield return new WaitForSeconds(knockbackTime);

        spriteRenderer.color = Color.white;
        isknockback = false;
    }

    //#. Obstacle 넉백 호출
    public void ObstacleKnockback(Vector2 hitSource)
    {
        StartCoroutine(ObstacleKnockbackRoutine(hitSource));
    }

    //#. Obstacle 넉백 루틴
    IEnumerator ObstacleKnockbackRoutine(Vector2 hitSource)
    {
        SoundManager.instance.SoundPlayer(SoundType.PlayerHit);

        rigid.velocity = Vector2.zero;
        isknockback = true;

        //#. 색상 설정
        spriteRenderer.color = new Color(1f, 0.3632075f, 0.3632075f, 1f);

        //#. 넉백
        rigid.AddForce(hitSource, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackTime);

        spriteRenderer.color = Color.white;
        isknockback = false;
    }

}
