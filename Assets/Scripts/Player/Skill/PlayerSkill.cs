using System;
using System.Collections;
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
    public float parryingCoolTime = 0;
    public float spesialCoolTime = 0;
    private float parryingTimer;
    private float SpecialTimer;
    [SerializeField] float minParryCd = 0.1f;
    [SerializeField] float minSpecialCd = 0.1f;

    [Header("스킬 UI")]
    public Image parrying;
    public Image spesial;
    public bool useParrying;
    public bool useSpesial;
    public int useSkillAmount = 30;

    [Header("콤보 설정 (3콤보)")]
    public float[] totalRatios = { 1.00f, 1.00f, 1.00f };
    public float[] windowStartPct = { 0.55f, 0.56f, 0.00f }; // 3타는 다음 없음
    public float[] windowEndPct = { 0.88f, 0.88f, 0.00f };
    public float inputBufferTime = 0.2f;   // 다음 타 입력 버퍼
    public AnimationClip[] attackClips;    // [0]=1타, [1]=2타, [2]=3타

    // ADD: 계산 캐시(매 프레임 환산)
    float[] curTotalSec = new float[3];
    float[] curWinS = new float[3];
    float[] curWinE = new float[3];

    [Header("콤보 공격 속도")]
    [SerializeField] float attackSpeedMul = 1f; // 1.0 = 기본, 1.25 = 25% 빠름

    [Space(10f)]
    [HideInInspector] public bool useSkill = true;
    [HideInInspector] public bool parryingUse = true;
    [HideInInspector] public bool synergyUse = true;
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

    [Header("입력 안정화")]
    [SerializeField] float comboEndGap = 0.12f;  // 3타 후 잠깐 쉬는 시간
    [SerializeField] float tapCooldown = 0.06f;  // 광클 디바운스
    float endLockTimer = 0f;                     // 콤보 종료 락 타이머
    float tapTimer = 0f;                         // 디바운스 타이머

    [SerializeField, Tooltip("마지막 타에서만 useSkill을 늦게 풀기 위한 지연 시간(초)")]
    float finalEndDelay = 0.1f; //막타 딜레이

    [SerializeField, Tooltip("마지막 타의 comboIndex (3타면 2)")]
    int lastComboIndex = 2; //막타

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
        stackManager = PlayerManager.instance.stackHP;
        foreach (var skill in skillColliders) skill.enabled = false;

        // 쿨타임 초기화(임시)
        parryingTimer = SpecialTimer = 100;
    }

    void Update()
    {
        if (PlayerManager.instance.playerHP.isDead) return;

        bool isInven = InventoryUI.instance.isInventory;
        bool isShop = InventoryUI.instance.isShop;
        bool isEsc = InventoryUI.instance.isEsc;

        // CHANGE: 공속 매 프레임 반영
        float atkMul = RuntimeStatsAggregator.instance?.stats.mul.attackSpeed ?? 1f;
        attackSpeedMul = Mathf.Max(0.01f, atkMul);
        animator.SetFloat("AttackSpeed", attackSpeedMul);

        // ADD: 타이머 감소
        if (tapTimer > 0f) tapTimer -= Time.deltaTime;
        if (endLockTimer > 0f) endLockTimer -= Time.deltaTime;

        // ADD: 현재 공격 클립 길이 × 비율 × (1/공속) → 실시간 초로 환산
        RecalcComboTimesWithClips();

        //#. 인벤토리/상점/ESC 안 켜졌을 때만 입력 처리
        if (!isInven && !isShop && !isEsc)
        {
            HandleInputs();
        }

        CurGetSynergy();
        SkillReuse();         // 쿨타임
        UpdateIconSkill();    // 스킬 아이콘
        UpdateCombo();        // 콤보 상태 갱신
    }

    // ADD: 클립 길이 기반 시간 환산
    void RecalcComboTimesWithClips()
    {
        float timeScale = 1f / attackSpeedMul;
        for (int i = 0; i < 3; i++)
        {
            float clipLen = (attackClips != null && i < attackClips.Length && attackClips[i] != null)
                ? attackClips[i].length : 0.5f;

            curTotalSec[i] = clipLen * totalRatios[i] * timeScale;
            curWinS[i] = clipLen * windowStartPct[i] * timeScale;
            curWinE[i] = clipLen * windowEndPct[i] * timeScale;
        }
    }

    void HandleInputs()
    {
        // CHANGE: 디바운스 된 에지 입력만 허용
        bool pressedE = Input.GetKeyDown(KeyCode.E) && tapTimer <= 0f;
        if (pressedE) tapTimer = tapCooldown;

        //#. 기본공격
        if (pressedE)
        {
            if (endLockTimer > 0f) return; // 이중 트리거 방지

            if (!isAttacking && useSkill)
            {
                StartCombo();
                animator.SetTrigger("isAttack1");
            }
            else
            {
                if (!bufferedAttack)
                {
                    bufferedAttack = true;
                    bufferTimer = inputBufferTime;
                }
            }
        }

        //#. 패링
        if (isParryingSkill && !notDoubleSkill && Input.GetKeyDown(KeyCode.W))
        {
            rigid.velocity = Vector2.zero;
            animator.SetTrigger("isParrying");
            Skill(1);
            useParrying = true;
            parryingTimer = 0;
            parryingUse = false;
            StartCoroutine(UsingSkill(1));
        }

        //#. 스페셜 공격
        if (isSpesialSkill && !notDoubleSkill && Input.GetKeyDown(KeyCode.Q))
        {
            if (stackManager.currentStackHP >= useSkillAmount && synergySkill.synergyKind != SynergyKind.None)
            {
                SoundManager.instance.SoundPlayer(SoundType.Jong);
                animator.SetTrigger("isJong");
                stackManager.Boom();
                SpecialTimer = 0;
                synergyUse = false;
                synergySkill.UseSynergySkill();
                Invoke(nameof(EndSpesial), skillDurations[2]);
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
        if (bufferedAttack)
        {
            bufferTimer -= Time.deltaTime;
            if (bufferTimer <= 0f) bufferedAttack = false;
        }

        if (!isAttacking) return;

        comboTimer += Time.deltaTime;

        // 점프 캔슬
        if (canCancelToJump)
        {
            if (jumpEarlyTimer > 0f) jumpEarlyTimer -= Time.deltaTime;

            bool pressedNow = Input.GetKey(KeyCode.Space);
            bool consumeEarly = earlyPressed && jumpEarlyTimer > 0f;

            if (pressedNow || consumeEarly)
            {
                earlyPressed = false;
                CancelComboToJump();
                return;
            }
        }

        // 다음 입력 윈도우
        if (comboIndex < 2)
        {
            var winStart = curWinS[comboIndex];
            var winEnd = curWinE[comboIndex];

            if (bufferedAttack && comboTimer >= winStart && comboTimer <= winEnd)
            {
                bufferedAttack = false;
                NextComboStep();
                return;
            }
        }

        // 현재 타 종료
        if (comboTimer > curTotalSec[comboIndex])
        {
            EndCombo();
        }
    }

    void StartCombo()
    {
        CancelInvoke(nameof(EndNomalAttack));
        isAttacking = true;
        useSkill = false;
        comboIndex = 0;
        comboTimer = 0f;
    }

    void NextComboStep()
    {
        comboIndex++;
        comboTimer = 0f;

        if (comboIndex == 1) animator.SetTrigger("isAttack2");
        else if (comboIndex == 2) animator.SetTrigger("isAttack3");
    }

    void EndCombo()
    {
        // 이미 종료된 콤보면(또 호출되었으면) 무시
        if (comboIndex < 0) return;

        bool isFinal = comboIndex >= lastComboIndex; // <- 오직 comboIndex로만 판단

        endLockTimer = comboEndGap;
        isAttacking = false;
        comboTimer = 0f;
        bufferedAttack = false;

        // comboIndex는 종료 상태 표시로 -1로 내려서 재호출 차단
        comboIndex = -1;

        if (isFinal)
        {
            // 마지막 타: 지연 후 해제
            // (여기선 CancelInvoke 안 함 — StartCombo에서 새 콤보 시작 시 정리됨)
            Invoke(nameof(EndNomalAttack), finalEndDelay);
        }
        else
        {
            // 중간에서 끊김: 즉시 해제
            useSkill = true;
            // 혹시 있을지 모를 예약 클린업 (방어적으로 OK)
            CancelInvoke(nameof(EndNomalAttack));
        }
    }

    void Skill(int index)
    {
        if (index < skillColliders.Length)
        {
            parryingUse = false;
            StartCoroutine(EnableSkillCollider(index));
        }
    }

    //#. 현재 시너지
    void CurGetSynergy()
    {
        switch (PlayerManager.instance.playerInventory.CurSynergyType())
        {
            case "광폭": spesialCoolTime = 6; break;
            case "법보": spesialCoolTime = 6; break;
            case "부적": spesialCoolTime = 5; break;
            default: spesialCoolTime = 0; break;
        }
    }

    //#. 스킬 쿨타임 UI
    void SkillReuse()
    {
        parryingTimer += Time.deltaTime;
        SpecialTimer += Time.deltaTime;

        float cdMul = RuntimeStatsAggregator.instance?.stats.mul.cooldown ?? 1f;

        float finalParryCd = Mathf.Max(minParryCd, parryingCoolTime * cdMul);
        float finalSpecialCd = Mathf.Max(minSpecialCd, spesialCoolTime * cdMul);

        isParryingSkill = parryingTimer >= finalParryCd;
        isSpesialSkill = SpecialTimer >= finalSpecialCd;

        parrying.fillAmount = Mathf.Clamp01(parryingTimer / finalParryCd);
        spesial.fillAmount = Mathf.Clamp01(SpecialTimer / finalSpecialCd);
    }

    //#. 시너지 아이콘
    void UpdateIconSkill()
    {
        if (notDoubleSkill)
        {
            if (skillNum == 2) parrying.color = Color.clear;
            else if (skillNum == 1) spesial.color = Color.clear;
        }
        else
        {
            parrying.color = Color.white;
            if (stackManager.currentStackHP >= useSkillAmount && synergySkill.synergyKind != SynergyKind.None)
                spesial.color = Color.white;
            else
                spesial.color = Color.clear;
        }
    }

    //#. 스킬 시전시 움직이지 못하게
    IEnumerator EnableSkillCollider(int index)
    {
        skillColliders[index].enabled = true;
        yield return new WaitForSeconds(skillDurations[index]);
        skillColliders[index].enabled = false;
        useParrying = false;
        parryingUse = true;
    }

    //#. 동시에 스킬 쓰지못하게
    IEnumerator UsingSkill(int index)
    {
        skillNum = index;
        notDoubleSkill = true;
        yield return new WaitForSeconds(0.5f);
        notDoubleSkill = false;
    }

    public void EndNomalAttack()
    {
        useSkill = true;
    }

    public void EndSpesial()
    {
        synergyUse = true;
    }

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

    void CancelComboToJump()
    {
        isAttacking = false;
        comboIndex = -1;
        comboTimer = 0f;
        animator.ResetTrigger("isAttack1");
        animator.ResetTrigger("isAttack2");
        animator.ResetTrigger("isAttack3");
        animator.SetBool("ComboWindow", false);
        useSkill = true;
        if (player != null) player.Jump();
    }

    void JumpCancel_Open()
    {
        canCancelToJump = true;
        earlyPressed = Input.GetKey(KeyCode.Space) || Input.GetKeyDown(KeyCode.Space);
        jumpEarlyTimer = earlyPressGrace;
    }

    void JumpCancel_Close()
    {
        canCancelToJump = false;
        jumpEarlyTimer = 0f;
        earlyPressed = false;
    }

    public void moveAttack()
    {
        float dir = transform.localScale.x;
        rigid.MovePosition(rigid.position + Vector2.right * dir * 0.5f);
    }

    public void Anim_ComboWindow_Open()
    {
        animator.SetBool("ComboWindow", false);
        SnapFacingToCurrentInput();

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

    public void Anim_Combo_End()
    {
        EndCombo();
    }

    public void AttackSound()
    {
        SoundManager.instance.SoundPlayer(SoundType.Attack);
    }
}
