using System;
using System.Collections;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerSkill : MonoBehaviour
{
    [Header("물리, 스킬진행시간")]
    public Collider2D[] skillColliders;
    public float[] skillDurations;

    [Header("스킬 쿨타임")]
    public bool isParryingSkill;
    public bool isSpesialSkill;
    private float parryingTimer;
    private float SpecialTimer;

    [Header("스킬 UI")]
    public Image parrying;
    public Image spesial;
    public bool useParrying;
    public bool useSpesial;

    [Header("콤보 설정 (3콤보)")]
    public float[] comboTotalTimes = { 0.45f, 0.5f, 0.6f };
    public float[] comboNextWinStarts = { 0.18f, 0.24f, 0.00f }; // 3타는 다음 없음
    public float[] comboNextWinEnds = { 0.36f, 0.42f, 0.00f };
    public float inputBufferTime = 0.2f;   // 다음 타 입력 버퍼

    [Header("콤보 공격 속도")]
    [SerializeField] float attackSpeedMul = 1f;       // 1.0 = 기본, 1.25 = 25% 빠름

    [Space(10f)]
    [HideInInspector] public bool useSkill = true;
    private bool notDoubleSkill;
    int skillNum = 0;
    
    [Space(10f)]
    int comboIndex = -1; // -1 = 비공격 상태
    float comboTimer = 0f;
    bool isAttacking = false;
    bool bufferedAttack = false;
    float bufferTimer = 0f;
    float playerDir;

    [Header("점프 취소(윈도우 전용)")]
    [SerializeField] private float earlyPressGrace = 0.06f;
    bool canCancelToJump = false;
    float jumpEarlyTimer = 0f;
    bool earlyPressed = false;

    StackManager stackManager;
    Animator animator;
    Rigidbody2D rigid;
    Player player;
    SpecialSkill synergySkill;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        player = GetComponent<Player>();
        synergySkill = GetComponentInChildren<SpecialSkill>();
    }

    void Start()
    {
        stackManager = PlayerManager.instace.stackHP;

        foreach (var skill in skillColliders) { skill.enabled = false; }

        // 쿨타임 초기화(임시)
        parryingTimer = SpecialTimer = 100;
    }

    void Update()
    {
        if(PlayerManager.instace.playerHP.isDead) { return; }

        bool isInven = InventoryUI.instance.isInventory;
        bool isShop = InventoryUI.instance.isShop;
        bool isEsc = InventoryUI.instance.isEsc;

        //#. 인벤토리 창 열었을때 행동 금지
        if (!isInven && !isShop && !isEsc)
        {
            HandleInputs(); //입력 분리
        }

        SkillReuse();  // 쿨타임
        UpdateIconSkill(); // 스페셜 스킬 아이콘

        UpdateCombo(); // 콤보 상태 갱신(항상)
        animator.SetFloat("AttackSpeed", attackSpeedMul); //공격 속도
    }

    void HandleInputs()
    {
        //#. 기본공격
        if (Input.GetKeyDown(KeyCode.E))
        {
            // 공격 중 아니면 1타 시작
            if (!isAttacking && useSkill)
            {
                StartCombo();
                animator.SetTrigger("isAttack1");
            }
            else
            {
                // 공격 중이면 버퍼에 저장 (다음 윈도우에서 체인)
                bufferedAttack = true;
                bufferTimer = inputBufferTime;
            }
        }

        //#. 패링
        if (isParryingSkill && !notDoubleSkill && Input.GetKeyDown(KeyCode.W))
        {
            animator.SetTrigger("isParrying");
            Skill(1);
            useParrying = true;
            parryingTimer = 0;
            useSkill = false;
            StartCoroutine(UsingSkill(1));
        }

        //#. 스페셜 공격
        if (isSpesialSkill && !notDoubleSkill && Input.GetKeyDown(KeyCode.Q))
        {
            if (stackManager.currentStackHP >= 20 && synergySkill.synergyKind != SynergyKind.None)
            {
                animator.SetTrigger("isJong");
                stackManager.Boom();
                SpecialTimer = 0;
                useSkill = false;
                synergySkill.UseSynergySkill();
                StartCoroutine(UsingSkill(2));
            }
            else
            {
                Debug.Log("스택 부족..");
            }
        }
    }

    void UpdateCombo()
    {
        // 버퍼 감소
        if (bufferedAttack)
        {
            bufferTimer -= Time.deltaTime;
            if(bufferTimer <= 0f) { bufferedAttack = false; }
        }

        if(!isAttacking) return;

        comboTimer += Time.deltaTime;

        //윈도우가 열려 있을 때만 점프 캔슬 판단
        if (canCancelToJump)
        {
            // 윈도우가 막 열렸을 때의 조기 입력 유예 감소
            if (jumpEarlyTimer > 0f) jumpEarlyTimer -= Time.deltaTime;

            bool pressedNow = Input.GetKey(KeyCode.Space);
            bool consumeEarly = earlyPressed && jumpEarlyTimer > 0f;

            if (pressedNow || consumeEarly)
            {
                earlyPressed = false; // 소모
                CancelComboToJump();
                return;
            }
        }

        // 다음 입력 윈도우에서 버퍼가 있으면 다음 타로
        if (comboIndex < 2) // 0,1타만 다음 윈도우 존재
        {
            var winStart = comboNextWinStarts[comboIndex];
            var winEnd = comboNextWinEnds[comboIndex];
            if (bufferedAttack && comboTimer >= winStart && comboTimer <= winEnd)
            {
                bufferedAttack = false;
                NextComboStep();
                return;
            }
        }

        // 현재 타 종료
        if (comboTimer > comboTotalTimes[comboIndex])
        {
            EndCombo(); // 윈도우 놓쳤으면 콤보 종료
        }
    }

    void StartCombo()
    {
        isAttacking = true;
        useSkill = false;          // 콤보 중 다른 스킬 차단(필요 시 규칙 수정)
        comboIndex = 0;
        comboTimer = 0f;
    }

    void NextComboStep()
    {
        comboIndex++;
        comboTimer = 0f;

        // 애니메이터 트리거 (각 타 별로)
        if (comboIndex == 1) animator.SetTrigger("isAttack2");
        else if (comboIndex == 2) animator.SetTrigger("isAttack3");
    }

    void EndCombo()
    {
        // 마지막 타가 아니고 버퍼가 남아 있어도 윈도우가 끝났다면 종료
        isAttacking = false;
        comboIndex = -1;
        comboTimer = 0f;
        useSkill = true; // 다른 스킬 재허용
    }

    void Skill(int index)
    {
        if(index < skillColliders.Length)
        {
            useSkill = false;

            StartCoroutine(EnableSkillCollider(index));//#. 콜라이더 활성화
        }
    }

    // 스킬 재사용시간
    void SkillReuse()
    {
        parryingTimer += Time.deltaTime;
        SpecialTimer += Time.deltaTime;

        isParryingSkill = parryingTimer >= 5;
        isSpesialSkill = SpecialTimer >= 3;

        parrying.fillAmount = Mathf.Clamp01(parryingTimer / 5f);
        spesial.fillAmount = Mathf.Clamp01(SpecialTimer / 3f);
    }

    //#. 스킬 아이콘 
    void UpdateIconSkill()
    {
        //#. 스킬 동시 사용 금지
        if (notDoubleSkill)
        {
            if (skillNum == 2)//#. 패링 사용중
                parrying.color = Color.clear;
            else if(skillNum == 1)//#. 스페셜 사용중
                spesial.color = Color.clear;
        }
        else
        {
            //#. 패링
            parrying.color = Color.white;

            //#. 스페셜 스킬 사용 여부
            if (stackManager.currentStackHP >= 20 && synergySkill.synergyKind != SynergyKind.None)
                spesial.color = Color.white;
            else
                spesial.color = Color.clear;
        }
    }

    //#. 스킬 사용시간
    IEnumerator EnableSkillCollider(int index)
    {
        skillColliders[index].enabled = true;
        yield return new WaitForSeconds(skillDurations[index]);
        skillColliders[index].enabled = false;
        useParrying = false;

        // 콤보 중이 아니라면만 useSkill 풀기
        if (!isAttacking) useSkill = true;
    }

    //#. 스킬 동시에 사용금지, 유예시간, 동타임에는 스킬 하나만 사용가능
    IEnumerator UsingSkill(int index)
    {
        skillNum = index;
        notDoubleSkill = true;
        yield return new WaitForSeconds(0.5f);
        notDoubleSkill = false;
    }

    //#. 애니메이션 이벤트 참조
    public void EndSpesial()
    {
        useSkill = true;
    }

    // 현재 누르고 있는 좌/우 입력을 읽어서 즉시 바라보는 방향으로 스냅
    void SnapFacingToCurrentInput()
    {
        playerDir = Input.GetAxisRaw("Horizontal");

        if (Math.Abs(playerDir) < 0.01f)
        {
            if (Input.GetKey(KeyCode.LeftArrow)) playerDir = -1f;
            if (Input.GetKey(KeyCode.RightArrow)) playerDir = 1f;
        }

        if (Math.Abs(playerDir) > 0.01f)
        {
            var sc = transform.localScale;
            sc.x = Math.Sign(playerDir) * Mathf.Abs(sc.x);
            transform.localScale = sc;
        }
    }

    //#. 다음 콤보 이어지는 구간 스페이바 -> 점프 취소 
    void CancelComboToJump()
    {
        isAttacking = false;
        comboIndex = -1;
        comboTimer = 0f;

        animator.ResetTrigger("isAttack1");
        animator.ResetTrigger("isAttack2");
        animator.ResetTrigger("isAttack3");
        animator.SetBool("ComboWindow", false);

        useSkill = true; // 다른 스킬 허용

        if (player != null) player.Jump(); // Player.cs 쪽 강제 점프
    }

    void JumpCancel_Open()
    {
        // 윈도우 “열릴 때만” 점프 판단을 시작
        canCancelToJump = true;

        // 윈도우 직전에 이미 스페이스를 누르고 있었던 경우를 짧게 허용
        earlyPressed = Input.GetKey(KeyCode.Space) || Input.GetKeyDown(KeyCode.Space);
        jumpEarlyTimer = earlyPressGrace;
    }

    //#. 애니메이션 이벤트 참조
    void JumpCancel_Close()
    {
        canCancelToJump = false;
        jumpEarlyTimer = 0f;
        earlyPressed = false;
    }

    // 플레이어 콤보 3타 공격때 앞으로 전진하면서 어택 -> 애니메이션 이벤트에서 설정
    public void moveAttack()
    {
        float dir = transform.localScale.x;
        rigid.MovePosition(rigid.position + Vector2.right * dir * 0.5f);
    }

    // 1) 콤보 창 열기/닫기 — Animator Bool을 켜고 끄기
    public void Anim_ComboWindow_Open()
    {
        animator.SetBool("ComboWindow", false);
        SnapFacingToCurrentInput(); //#. 방향 Input Check

        // 이미 E를 눌러서 버퍼가 있다면, 여기서 바로 다음 트리거 발사
        if (bufferedAttack && comboIndex >= 0 && comboIndex < 2)
        {
            bufferedAttack = false;
            if (comboIndex == 0) animator.SetTrigger("isAttack2");
            else animator.SetTrigger("isAttack3");
        }
    }

    public void Anim_ComboWindow_Close()
    {
        animator.SetBool("ComboWindow", true);
    }

    // 2) 현재 타 끝 — 콤보 종료(선택)
    public void Anim_Combo_End()
    {
        EndCombo();
    }

    // 애니메이션 이벤트에 넣는 사운드
    public void AttackSound()
    {
        SoundManager.instance.SoundPlayer(SoundType.Attack);
    }
}
