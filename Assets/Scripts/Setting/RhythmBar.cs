using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RhythmBar : MonoBehaviour
{
    [Header("Refs")]
    public RectTransform trackRect;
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

    [Header("Handles (Preplaced)")]
    [Tooltip("씬에 미리 배치한 왼쪽 -> 중앙으로 이동하는 핸들들")]
    public RectTransform[] leftHandles;
    [Tooltip("씬에 미리 배치한 오른쪽 -> 중앙으로 이동하는 핸들들")]
    public RectTransform[] rightHandles;

    [Header("Optional: 자동 수집")]
    [Tooltip("켜면 아래 그룹의 자식들을 순서대로 핸들 배열로 채움")]
    public bool autoCollectChildren = false;
    public RectTransform leftGroup;   // 자식들을 leftHandles로 자동 수집
    public RectTransform rightGroup;  // 자식들을 rightHandles로 자동 수집

    // ==== 내부 상태 ====
    int _activeBeats;                 // 실제 사용 비트 수 (beatsPerBar와 배열 길이의 min)
    int _cachedBeatsPerBar = -1;
    bool _rebuildQueued;

    float _templateY;                 // 핸들 템플릿 기준 Y (첫 핸들로부터)
    float _nextInputAllowedTime = -999f;
    int _lastBeatFired = -1;
    long _lastLoopIndexFired = -1;
    Coroutine _flashCo;

    // 캐시된 좌표/경계
    Rect _lastTrackRectRect;
    float _leftEdge, _rightEdge;
    float _centerXLocal;
    Vector3 _lastCenterWorld;
    bool _hasCenterAnchor;

    // 곡선 LUT(미세 최적화)
    const int CurveSamples = 128;
    readonly float[] _curveLut = new float[CurveSamples + 1];

    float PeriodSeconds =>
        Mathf.Max(0.0001f, (60f / Mathf.Max(1f, bpm)) * Mathf.Max(1, beatsPerBar) * Mathf.Max(1, barsPerLoop));

    void Awake()
    {
        if (autoCollectChildren) CollectChildren();
        ValidateHandles(true);   // 경고/세팅
        BuildCurveLut();
        CacheLayoutImmediate(true);
        BuildHandles();          // 활성/비활성 토글만
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        _rebuildQueued = true;
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null) return;
            if (!_rebuildQueued) return;
            if (!Application.isPlaying)
            {
                if (autoCollectChildren) CollectChildren();
                ValidateHandles(false);
                BuildCurveLut();
                CacheLayoutImmediate(true);
                BuildHandles();
                _rebuildQueued = false;
            }
        };
    }
#endif

    void LateUpdate()
    {
        if (_rebuildQueued && Application.isPlaying)
        {
            if (autoCollectChildren) CollectChildren();
            ValidateHandles(false);
            BuildCurveLut();
            CacheLayoutImmediate(true);
            BuildHandles();
            _rebuildQueued = false;
        }

        if (_cachedBeatsPerBar != beatsPerBar)
        {
            BuildHandles(); // beatsPerBar 변경 시 활성 개수만 갱신
        }
    }

    void Update()
    {
        if (!trackRect || _activeBeats <= 0) return;

        CacheLayoutImmediate(false);

        float period = PeriodSeconds;
        float t = Time.unscaledTime; // 타임스케일 무시(UI/입력 일관)
        float norm = t / period;
        norm = norm - Mathf.Floor(norm); // 0..1
        long loopIndex = (long)(t / period);

        // 위치 계산
        float y = overrideY ? fixedY : _templateY;
        int N = _activeBeats;
        float invN = 1f / N;

        for (int i = 0; i < N; i++)
        {
            float phase = norm + i * invN;
            phase = phase - Mathf.Floor(phase);      // 0..1
            float eased = EvalCurveFast(phase);      // LUT

            float xL = Mathf.Lerp(_leftEdge, _centerXLocal, eased);
            float xR = Mathf.Lerp(_rightEdge, _centerXLocal, eased);

            if (leftHandles[i])
                leftHandles[i].anchoredPosition = new Vector2(xL, y);
            if (rightHandles[i])
                rightHandles[i].anchoredPosition = new Vector2(xR, y);
        }

        // 입력
        if (Input.GetKeyDown(KeyCode.Space) && t >= _nextInputAllowedTime)
        {
            _nextInputAllowedTime = t + inputCooldown;
            TryJudge(norm, period, loopIndex);
        }
    }

    // ==== 핸들 준비(활성/비활성만) ====
    void BuildHandles()
    {
        if (!trackRect) return;

        // 실제 사용할 개수 = beatsPerBar 와 두 배열 길이의 최소값
        _activeBeats = Mathf.Min(
            Mathf.Max(1, beatsPerBar),
            Mathf.Min(leftHandles?.Length ?? 0, rightHandles?.Length ?? 0)
        );

        // 초과분 비활성 / 사용분 활성
        ToggleArray(leftHandles, _activeBeats);
        ToggleArray(rightHandles, _activeBeats);

        // Y 기준값은 첫 활성 핸들의 y를 사용
        _templateY = 0f;
        for (int i = 0; i < _activeBeats; i++)
        {
            if (leftHandles[i])
            {
                _templateY = leftHandles[i].anchoredPosition.y;
                break;
            }
        }

        _cachedBeatsPerBar = beatsPerBar;
    }

    static void ToggleArray(RectTransform[] arr, int activeCount)
    {
        if (arr == null) return;
        for (int i = 0; i < arr.Length; i++)
        {
            if (!arr[i]) continue;
            bool active = i < activeCount;
            if (arr[i].gameObject.activeSelf != active)
                arr[i].gameObject.SetActive(active);
        }
    }

    // ==== 자동 수집 ====
    void CollectChildren()
    {
        if (leftGroup)
        {
            int n = leftGroup.childCount;
            leftHandles = new RectTransform[n];
            for (int i = 0; i < n; i++)
                leftHandles[i] = leftGroup.GetChild(i) as RectTransform;
        }
        if (rightGroup)
        {
            int n = rightGroup.childCount;
            rightHandles = new RectTransform[n];
            for (int i = 0; i < n; i++)
                rightHandles[i] = rightGroup.GetChild(i) as RectTransform;
        }
    }

    // ==== 유효성 검사 ====
    void ValidateHandles(bool logWarnings)
    {
        int l = leftHandles?.Length ?? 0;
        int r = rightHandles?.Length ?? 0;

        if (l == 0 || r == 0)
        {
            return;
        }
        if (l != r && logWarnings)
            Debug.LogWarning($"[RhythmBar] 좌/우 핸들 개수가 다릅니다. (left:{l}, right:{r}) 더 작은 쪽 기준으로 동작합니다.");

        // 모든 핸들 Raycast Target 끄기(있다면)
        for (int i = 0; i < l; i++)
            if (leftHandles[i] && leftHandles[i].TryGetComponent<Image>(out var imgL)) imgL.raycastTarget = false;
        for (int i = 0; i < r; i++)
            if (rightHandles[i] && rightHandles[i].TryGetComponent<Image>(out var imgR)) imgR.raycastTarget = false;
    }

    // ==== 레이아웃 캐시 ====
    void CacheLayoutImmediate(bool force)
    {
        if (!trackRect) return;

        var r = trackRect.rect;
        bool rectChanged = force || r.width != _lastTrackRectRect.width || r.height != _lastTrackRectRect.height;

        if (rectChanged)
        {
            _lastTrackRectRect = r;
            _leftEdge = r.xMin + leftPaddingPx;
            _rightEdge = r.xMax - rightPaddingPx;
        }

        _hasCenterAnchor = centerAnchor;
        if (_hasCenterAnchor)
        {
            Vector3 cw = centerAnchor.position;
            if (force || (cw - _lastCenterWorld).sqrMagnitude > 0.000001f || rectChanged)
            {
                _lastCenterWorld = cw;
                _centerXLocal = trackRect.InverseTransformPoint(cw).x;
            }
        }
        else
        {
            _centerXLocal = (_leftEdge + _rightEdge) * 0.5f;
        }
    }

    // ==== 곡선 LUT ====
    void BuildCurveLut()
    {
        for (int i = 0; i <= CurveSamples; i++)
        {
            float u = (float)i / CurveSamples;
            _curveLut[i] = motionCurve.Evaluate(u);
        }
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    float EvalCurveFast(float u)
    {
        float f = u * CurveSamples;
        int i = (int)f;
        float t = f - i;
        if (i < 0) return _curveLut[0];
        if (i >= CurveSamples) return _curveLut[CurveSamples];
        return _curveLut[i] + (_curveLut[i + 1] - _curveLut[i]) * t;
    }

    // ==== 판정 ====
    (float minDistSec, int nearestBeatIdx) GetNearestBeat(float norm, float period)
    {
        int N = _activeBeats;
        float invN = 1f / N;

        float minD = float.PositiveInfinity;
        int minIdx = -1;

        for (int i = 0; i < N; i++)
        {
            float phase = norm + i * invN;
            phase -= Mathf.Floor(phase);
            float toNext = (1f - phase) * period;
            float sincePrev = phase * period;
            float d = (toNext < sincePrev) ? toNext : sincePrev;

            if (d < minD) { minD = d; minIdx = i; }
        }
        return (minD, minIdx);
    }

    //#. 공격
    public bool IsPerfectNow(float extraWindow = 0f)
    {
        if (!trackRect || _activeBeats <= 0) return false;

        float period = PeriodSeconds;
        float t = Time.unscaledTime;
        float norm = t / period;
        norm = norm - Mathf.Floor(norm); // 0..1

        var (d, _) = GetNearestBeat(norm, period);
        return d <= (perfectWindow + Mathf.Max(0f, extraWindow));
    }

    void TryJudge(float norm, float period, long loopIndex)
    {
        if (!player || player.jumpCount != 1) return;

        var (d, beatIdx) = GetNearestBeat(norm, period);
        if (beatIdx < 0 || d > perfectWindow) return;
        if (loopIndex == _lastLoopIndexFired && beatIdx == _lastBeatFired) return;

        if (!player.TryRhythmDoubleJump()) return;

        FlashDrum();
        _lastLoopIndexFired = loopIndex;
        _lastBeatFired = beatIdx;
    }

    public void FlashDrum()
    {
        if (!drum) return;
        if (_flashCo != null) StopCoroutine(_flashCo);
        _flashCo = StartCoroutine(DrumFlashCo());
    }

    IEnumerator DrumFlashCo()
    {
        var original = drum.color;
        drum.color = Color.yellow;
        yield return new WaitForSecondsRealtime(0.1f);
        drum.color = original;
        _flashCo = null;
    }

    [ContextMenu("Rebuild Handles (No-Alloc)")]
    void RebuildHandlesContext()
    {
        if (autoCollectChildren) CollectChildren();
        ValidateHandles(false);
        BuildCurveLut();
        CacheLayoutImmediate(true);
        BuildHandles();
    }
}