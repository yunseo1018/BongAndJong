using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RhythmBar : MonoBehaviour
{
    [Header("Refs")]
    public RectTransform trackRect;   // 바 전체
    public RectTransform handleRect;  // 움직이는 빨간 점
    public Player player;     // 더블점프 함수 가진 스크립트(예시)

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

        // 0~period 구간의 현재 시간(좌→우 진행)
        float t = Mathf.Repeat(Time.time, periodSeconds);
        // 0~1 정규화
        float norm = t / periodSeconds;

        // 핸들을 바의 좌우 안에서 선형 이동
        var r = trackRect.rect;
        float xLocal = Mathf.Lerp(r.xMin, r.xMax, norm);
        var local = handleRect.localPosition;
        handleRect.localPosition = new Vector3(xLocal, local.y, local.z);

        // 입력
        if (Input.GetKeyDown(KeyCode.Space) && Time.time - lastInputTime > inputCooldown)
        {
            lastInputTime = Time.time;
            JudgeAndAct(t);
        }
    }

    // loop 구간에서의 시간 거리(양수) : beat와 t 사이의 최단 거리
    float LoopDistance(float t, float beat, float period)
    {
        float raw = Mathf.Abs(t - beat);
        return Mathf.Min(raw, period - raw);
    }

    void JudgeAndAct(float currentT)
    {
        float d = LoopDistance(currentT, beatTimeSec, periodSeconds);

        if (d <= perfectWindow)
        {
            onPerfect?.Invoke();
            TryDoubleJump();
        }
        else if (d <= goodWindow)
        {
            onGood?.Invoke();
            TryDoubleJump();
        }
        else
        {
            onMiss?.Invoke();
            // 미스 연출만 하고 끝
        }
    }

    void TryDoubleJump()
    {
        if (player == null) return;
        // 네 프로젝트 규약에 맞게 바꿔줘
        // 예시1) 전용 함수가 있을 때
        player.Jump();

        // 예시2) 점프 카운트를 1 추가하는 식이라면:
        // player.ForceConsumeDoubleJump();  또는
        // player.AllowNextJumpAsDouble();
    }
}
