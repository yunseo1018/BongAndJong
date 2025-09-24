using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class RhythmBar : MonoBehaviour
{
    [Header("Refs")]
    public RectTransform trackRect;   // 바 전체
    public RectTransform handleRect;  // 움직이는 빨간 점
    public Player player;     // 더블점프 함수 가진 스크립트(예시)
    public Image drum;

    [Header("Timing")]
    [Tooltip("전체 주기(초). 왼쪽 0초 → 오른쪽 period → 다시 0초")]
    public float periodSeconds = 4f;
    [Tooltip("목표 타이밍(초). 가운데면 2초")]
    public float beatTimeSec = 2f;

    [Header("Judgement Windows (seconds)")]
    [Tooltip("퍼펙트 윈도우 ±초")]
    public float perfectWindow = 0.08f;
    [Tooltip("굿 윈도우 ±초 (퍼펙트 바깥~굿 안쪽)")]
    public float goodWindow = 0.18f;

    [Header("Misc")]
    [Tooltip("같은 프레임에 중복 판정 방지 쿨타임")]
    public float inputCooldown = 0.15f;

    public UnityEvent onPerfect;   // 퍼펙트시 추가 이펙트/사운드 연결
    public UnityEvent onGood;      // 굿시 추가 이펙트/사운드 연결
    public UnityEvent onMiss;      // 미스시

    float lastInputTime = -999f;

    void Reset() { periodSeconds = 4f; beatTimeSec = 2f; }

    void Update()
    {
        if (periodSeconds <= 0f || trackRect == null || handleRect == null) return;

        float t = Mathf.Repeat(Time.time, periodSeconds);
        float norm = t / periodSeconds;

        // 핸들 움직임
        var r = trackRect.rect;
        float xLocal = Mathf.Lerp(r.xMin, r.xMax, norm);
        var lp = handleRect.localPosition;
        handleRect.localPosition = new Vector3(xLocal, lp.y, lp.z);

        // 입력
        if (Input.GetKeyDown(KeyCode.Space) && Time.time - lastInputTime > inputCooldown && player.jumpCount == 1)
        {
            lastInputTime = Time.time;
            JudgeAndAct(t);
        }
    }

    float LoopDistance(float t, float beat, float period)
    {
        float raw = Mathf.Abs(t - beat);
        return Mathf.Min(raw, period - raw);
    }

    void JudgeAndAct(float currentT)
    {
        float d = LoopDistance(currentT, beatTimeSec, periodSeconds);

        //#. 일단 페펙트 타임만 사용 굿타임은 보류
        if (d <= perfectWindow)
        {
            onPerfect?.Invoke();
            SoundManager.instance.SoundPlayer(SoundType.Drum);
            TryDoubleJump();
        }
        //else if (d <= goodWindow)
        //{
        //    onGood?.Invoke();
        //    TryDoubleJump();
        //}
        else
        {
            onMiss?.Invoke();
        }
    }

    void TryDoubleJump()
    {
        if (player == null) return;
        // 공중 + 1단 점프 후 + 아직 더블 미사용일 때만 true
        bool ok = player.TryRhythmDoubleJump();
        
        // 원하면 ok 여부에 따라 추가 이펙트/사운드 분기 가능
        // if (!ok) onMiss?.Invoke();
    }

    //#. 성공 이벤트
    public void DoubleJumpSuccess()
    {
        drum.color = Color.yellow;
        Invoke(nameof(SelfRuturnDrum), 0.25f);
    }

    void SelfRuturnDrum()
    {
        drum.color = Color.white;
    }
}

