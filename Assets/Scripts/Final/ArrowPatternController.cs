using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ArrowRoutine { RandomPairs, Pattern13_vs_24 }
public enum ArrowSideMode { Parallel, Sequential }

public class ArrowPatternController : MonoBehaviour
{
    [Header("Muzzles (왼쪽/오른쪽 각각 4개)")]
    public Transform[] leftMuzzles = new Transform[4];
    public Transform[] rightMuzzles = new Transform[4];

    [Header("Projectile & Telegraph")]
    public float projectileSpeed = 12f;
    public float projectileRange = 18f;
    public float chargeTime = 1.2f;
    public float laserStartWidth = 0.4f;
    public float laserEndWidth = 0.12f;

    [Header("LineRenderer/Visuals")]
    public Material laserMaterial;
    public string laserSortingLayerName = "Default";
    public int laserSortingOrder = 100;
    public Color laserColor = new Color(1f, 0f, 0f, 0.35f);

    [Header("Timing")]
    public float betweenSegments = 0.35f;
    public float restAfterCycle = 10f;
    public ArrowSideMode sideMode = ArrowSideMode.Parallel;

    [Header("Routine2 옵션")]
    public bool randomizePairsEachCycle = true;
    public bool leftUse12 = true;
    public bool rightUse12 = false;

    [Header("Pooler/Anim")]
    public BulletPooler bulletPooler;
    public Animator bossAnim;                 // 장전 시작 때 애니 호출
    public string summonTrigger = "isSummon1";

    [Header("Control")]
    public ArrowRoutine routine = ArrowRoutine.RandomPairs;

    [Header("Debug")]
    public bool debugLogs = false;

    Coroutine loop;
    bool running;

    readonly Dictionary<Transform, LineRenderer> lrCache = new();

    void OnDisable() => StopPattern();

    public void StartPattern()
    {
        if (running) { if (debugLogs) Debug.Log("[Arrow] already running"); return; }
        running = true;
        if (debugLogs) Debug.Log("[Arrow] StartPattern");
        loop = StartCoroutine(RunLoop());
    }

    public void StopPattern()
    {
        if (!running) { if (debugLogs) Debug.Log("[Arrow] not running"); return; }
        running = false;
        if (loop != null) StopCoroutine(loop);
        loop = null;
        foreach (var kv in lrCache) if (kv.Value) kv.Value.enabled = false;
        if (debugLogs) Debug.Log("[Arrow] StopPattern");
    }

    IEnumerator RunLoop()
    {
        while (running)
        {
            if (routine == ArrowRoutine.Pattern13_vs_24)
            {
                yield return FireSide(leftMuzzles, new int[] { 0, 2 }, +1);
                yield return WaitIfRunning(betweenSegments);
                yield return FireSide(rightMuzzles, new int[] { 1, 3 }, -1);
            }
            else
            {
                var leftIdx = PickRandomPair();
                var rightIdx = ComplementPair(leftIdx);
                yield return FireSide(leftMuzzles, leftIdx, +1);
                yield return WaitIfRunning(betweenSegments);
                yield return FireSide(rightMuzzles, rightIdx, -1);
            }
            yield return WaitIfRunning(restAfterCycle);
        }
    }

    IEnumerator FireSide(Transform[] muzzles, int[] idx, int dirSign)
    {
        var list = new List<Transform>(2);
        foreach (var i in idx)
            if (i >= 0 && i < muzzles.Length && muzzles[i] != null) list.Add(muzzles[i]);
        if (list.Count == 0) yield break;

        if (sideMode == ArrowSideMode.Parallel)
        {
            int done = 0;
            foreach (var m in list)
                StartCoroutine(TelegraphAndFire(m, dirSign, () => done++));
            while (running && done < list.Count) yield return null;
        }
        else
        {
            foreach (var m in list)
            {
                yield return TelegraphAndFire(m, dirSign);
                if (!running) yield break;
            }
        }
    }

    IEnumerator TelegraphAndFire(Transform muzzle, int dirSign, System.Action onDone = null)
    {
        // 장전 시작 애니 (한 발사마다)
        bossAnim?.SetTrigger(summonTrigger);

        var lr = GetOrCreateLR(muzzle);
        lr.enabled = true;

        float t = 0f;
        Vector3 origin = muzzle.position;
        Vector3 end = origin + Vector3.right * dirSign * projectileRange;

        while (running && t < chargeTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / Mathf.Max(0.0001f, chargeTime));

            float w = Mathf.Lerp(laserStartWidth, laserEndWidth, k * k);
            lr.startWidth = lr.endWidth = w;

            var c = laserColor;
            c.a = Mathf.Lerp(laserColor.a, 0.85f, k);
            lr.startColor = lr.endColor = c;

            lr.SetPosition(0, origin);
            lr.SetPosition(1, end);
            yield return null;
        }

        lr.enabled = false;

        // 발사
        float life = projectileRange / Mathf.Max(0.01f, projectileSpeed);
        if (bulletPooler != null)
        {
            bulletPooler.SpawnBossBullet(origin, dirSign, projectileSpeed, life);
            SoundManager.instance.SoundPlayer(SoundType.RangeEnemyFire);
        }
        else Debug.LogWarning("[Arrow] bulletPooler 미지정 - 발사 스킵");

        onDone?.Invoke();
    }

    LineRenderer GetOrCreateLR(Transform muzzle)
    {
        if (!muzzle) return null;
        if (lrCache.TryGetValue(muzzle, out var lr) && lr) return lr;

        var go = new GameObject($"Laser_{muzzle.name}");
        go.transform.SetParent(muzzle, false);
        lr = go.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.useWorldSpace = true;

        if (laserMaterial != null) lr.material = laserMaterial;
        else
        {
            var shader = Shader.Find("Unlit/Color");
            lr.material = shader ? new Material(shader) : new Material(Shader.Find("Sprites/Default"));
        }

        lr.startWidth = lr.endWidth = laserStartWidth;
        lr.numCapVertices = 2;
        lr.sortingLayerName = laserSortingLayerName;
        lr.sortingOrder = laserSortingOrder;
        lr.startColor = lr.endColor = laserColor;
        lr.enabled = false;

        lrCache[muzzle] = lr;
        return lr;
    }

    IEnumerator WaitIfRunning(float seconds)
    {
        float t = 0f;
        while (running && t < seconds) { t += Time.deltaTime; yield return null; }
    }

    static int[] PickRandomPair()
    {
        int a = Random.Range(0, 4);
        int b; do { b = Random.Range(0, 4); } while (b == a);
        if (a > b) (a, b) = (b, a);
        return new[] { a, b };
    }
    static int[] ComplementPair(int[] left)
    {
        var set = new HashSet<int>(left);
        var list = new List<int>(2);
        for (int i = 0; i < 4; i++) if (!set.Contains(i)) list.Add(i);
        return list.ToArray();
    }
}