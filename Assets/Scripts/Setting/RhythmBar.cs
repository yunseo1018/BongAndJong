using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RhythmBar : MonoBehaviour
{
    [Header("Refs")]
    public RectTransform trackRect;
    public RectTransform handleTemplate;    // 비활성 프리팹 권장
    public RectTransform centerAnchor;      // 중앙 기준(드럼 이미지 RectTransform 등)
    public Player player;
    public Image drum;                      // 성공시 노란색 플래시

    [Header("Beat / Tempo")]
    [Range(1, 16)] public int beatsPerBar = 4;  // 4비트
    public float bpm = 120f;                    // 120 -> 0.5s/beat
    public int barsPerLoop = 1;                 // 한 루프=1마디

    [Header("Layout")]
    public float leftPaddingPx = 0f, rightPaddingPx = 0f;
    public bool overrideY = true;
    public float fixedY = 0f;
    public AnimationCurve motionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Judge")]
    [Tooltip("퍼펙트 판정 윈도우(±초)")]
    public float perfectWindow = 0.06f;

    [Header("Input")]
    public float inputCooldown = 0.15f;  // 같은 프레임/연타 중복 방지

    // ==== 내부 상태 ====
    readonly List<RectTransform> leftHandles = new();
    readonly List<RectTransform> rightHandles = new();

    // 풀(비활성 핸들 보관)
    readonly Queue<RectTransform> pool = new();

    float templateY;
    float nextInputAllowedTime = -999f;
    int lastBeatFired = -1;        // 마지막으로 성공 처리한 비트 인덱스
    long lastLoopIndexFired = -1;   // 마지막으로 성공 처리한 루프 인덱스
    bool _rebuildQueued;
    int _cachedBeatsPerBar = -1;

    Coroutine flashCo;

    float PeriodSeconds =>
        Mathf.Max(0.0001f, (60f / Mathf.Max(1f, bpm)) * Mathf.Max(1, beatsPerBar) * Mathf.Max(1, barsPerLoop));

    void Awake()
    {
        if (!trackRect || !handleTemplate) return;
        if (handleTemplate.gameObject.activeSelf) handleTemplate.gameObject.SetActive(false);
        templateY = handleTemplate.anchoredPosition.y;
        BuildHandles();
    }

    void OnValidate()
    {
        _rebuildQueued = true; // 여기선 플래그만 세팅
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null) return;
            if (!_rebuildQueued) return;
            if (!Application.isPlaying)
            {
                BuildHandles();   // 에디터 정지 상태에서만 즉시 빌드
                _rebuildQueued = false;
            }
        };
#endif
    }

    void LateUpdate()
    {
        if (_rebuildQueued && Application.isPlaying)
        {
            BuildHandles();         // 플레이 중에는 다음 프레임에 안전하게
            _rebuildQueued = false;
        }

        if (_cachedBeatsPerBar != beatsPerBar)
        {
            BuildHandles();         // 런타임에 비트 수 바뀌면 리빌드
        }
    }

    // ==== 풀링 기반 핸들 빌드 ====
    void BuildHandles()
    {
        if (!trackRect || !handleTemplate) return;

        // 현재 활성 핸들들을 모두 풀에 반환(SetActive=false)
        ReturnAllToPool(leftHandles);
        ReturnAllToPool(rightHandles);
        leftHandles.Clear();
        rightHandles.Clear();

        // 필요 개수만큼 풀 보충(좌/우 합계 = beatsPerBar * 2)
        EnsurePoolSize(beatsPerBar * 2);

        // 좌/우에 원하는 수만큼 렌트해서 활성화
        for (int i = 0; i < beatsPerBar; i++) leftHandles.Add(RentHandle());
        for (int i = 0; i < beatsPerBar; i++) rightHandles.Add(RentHandle());

        _cachedBeatsPerBar = beatsPerBar;
    }

    void ReturnAllToPool(List<RectTransform> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            ReturnHandle(list[i]);
        }
    }

    void EnsurePoolSize(int desiredTotal)
    {
        while (pool.Count < desiredTotal)
        {
            var h = Instantiate(handleTemplate, trackRect);
            CopyRect(handleTemplate, h);
            h.gameObject.SetActive(false);
            pool.Enqueue(h);
        }
    }

    RectTransform RentHandle()
    {
        var h = (pool.Count > 0) ? pool.Dequeue() : Instantiate(handleTemplate, trackRect);
        CopyRect(handleTemplate, h);   // 템플릿 설정 동기화
        h.gameObject.SetActive(true);
        return h;
    }

    void ReturnHandle(RectTransform h)
    {
        if (!h) return;
        h.gameObject.SetActive(false);
        pool.Enqueue(h);
    }

    void CopyRect(RectTransform src, RectTransform dst)
    {
        dst.anchorMin = src.anchorMin; dst.anchorMax = src.anchorMax;
        dst.pivot = src.pivot; dst.sizeDelta = src.sizeDelta;
        dst.localScale = src.localScale; dst.rotation = src.rotation;
    }

    void Update()
    {
        if (!trackRect || leftHandles.Count == 0 || rightHandles.Count == 0) return;

        float period = PeriodSeconds;
        float t = Time.unscaledTime; // 타임스케일 무시(UI/입력 일관)
        float norm = Mathf.Repeat(t / period, 1f); // 0..1
        long loopIndex = (long)Mathf.Floor(t / period);

        // 위치 계산
        var r = trackRect.rect;
        float leftEdge = r.xMin + leftPaddingPx;
        float rightEdge = r.xMax - rightPaddingPx;
        float centerX = centerAnchor
            ? trackRect.InverseTransformPoint(centerAnchor.position).x
            : (leftEdge + rightEdge) * 0.5f;
        float y = overrideY ? fixedY : templateY;

        int N = beatsPerBar;
        for (int i = 0; i < N; i++)
        {
            float phase = Mathf.Repeat(norm + (float)i / N, 1f); // 0 -> 1 도착
            float eased = Mathf.Clamp01(motionCurve.Evaluate(phase));

            float xL = Mathf.Lerp(leftEdge, centerX, eased);
            float xR = Mathf.Lerp(rightEdge, centerX, eased);

            leftHandles[i].anchoredPosition = new Vector2(xL, y);
            rightHandles[i].anchoredPosition = new Vector2(xR, y);
        }

        // 입력
        if (Input.GetKeyDown(KeyCode.Space)
            && t >= nextInputAllowedTime)
        {
            nextInputAllowedTime = t + inputCooldown; // 중복 입력 쿨다운
            TryJudge(norm, period, loopIndex);
        }
    }

    // 가장 가까운 도착 시점과 그 "비트 인덱스"를 반환
    (float minDistSec, int nearestBeatIdx) GetNearestBeat(float norm, float period)
    {
        int N = beatsPerBar;
        float minD = float.PositiveInfinity;
        int minIdx = -1;

        for (int i = 0; i < N; i++)
        {
            float phase = Mathf.Repeat(norm + (float)i / N, 1f);
            float toNext = (1f - phase) * period;
            float sincePrev = phase * period;
            float d = (toNext < sincePrev) ? toNext : sincePrev;

            if (d < minD) { minD = d; minIdx = i; }
        }
        return (minD, minIdx);
    }

    void TryJudge(float norm, float period, long loopIndex)
    {
        // 0) 1단 점프 상태에서만
        if (player == null || player.jumpCount != 1) return;

        // 1) 가장 가까운 비트
        var (d, beatIdx) = GetNearestBeat(norm, period);
        if (beatIdx < 0 || d > perfectWindow) return;

        // 2) 같은 루프/같은 비트 중복 방지
        if (loopIndex == lastLoopIndexFired && beatIdx == lastBeatFired) return;

        // 3) 실제 더블점프 성공시에만 연출/잠금
        bool ok = player.TryRhythmDoubleJump();
        if (!ok) return;

        FlashDrum();

        lastLoopIndexFired = loopIndex;
        lastBeatFired = beatIdx;
    }

    void FlashDrum()
    {
        if (!drum) return;
        if (flashCo != null) StopCoroutine(flashCo);
        flashCo = StartCoroutine(DrumFlashCo());
    }

    IEnumerator DrumFlashCo()
    {
        var original = drum.color;
        drum.color = Color.yellow;
        yield return new WaitForSecondsRealtime(0.25f);
        drum.color = original;
        flashCo = null;
    }

    // 에디터 메뉴에서 수동 리빌드(선택)
    [ContextMenu("Rebuild Handles (Pool)")]
    void RebuildHandlesContext() => BuildHandles();
}
