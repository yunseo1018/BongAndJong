using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SideFireMode { Parallel, Sequential }

public class ArrowPatternController : MonoBehaviour
{
    [Header("Left/Right Turrets (여러 개 가능)")]
    public ArrowTurret[] leftTurrets;
    public ArrowTurret[] rightTurrets;

    [Header("Pattern")]
    public float restAfterBoth = 10f;
    public SideFireMode sideMode = SideFireMode.Parallel; // 같은 사이드에서 동시에? 차례로?

    Coroutine loop;
    readonly List<Coroutine> _activeVolleys = new();
    bool running;

    public void StartPattern()
    {
        if (running) return;
        running = true;
        loop = StartCoroutine(Run());
    }

    public void StopPattern()
    {
        if (!running) return;
        running = false;

        // 메인 루프 중지
        if (loop != null) StopCoroutine(loop);
        loop = null;

        // 진행 중인 사이드 발사도 모두 중지
        foreach (var c in _activeVolleys)
            if (c != null) StopCoroutine(c);
        _activeVolleys.Clear();
    }

    IEnumerator Run()
    {
        while (running)
        {
            // 왼쪽 사이드 발사
            yield return StartCoroutine(FireSideVolley(leftTurrets));

            // 오른쪽 사이드 발사
            yield return StartCoroutine(FireSideVolley(rightTurrets));

            // 휴식
            float t = 0f;
            while (running && t < restAfterBoth) { t += Time.deltaTime; yield return null; }
        }
    }

    IEnumerator FireSideVolley(ArrowTurret[] turrets)
    {
        if (turrets == null || turrets.Length == 0) yield break;

        if (sideMode == SideFireMode.Sequential)
        {
            // 같은 사이드에서 순차 발사
            for (int i = 0; i < turrets.Length && running; i++)
            {
                var t = turrets[i];
                if (!t) continue;
                yield return StartCoroutine(t.FireVolley());
            }
        }
        else // Parallel
        {
            // 같은 사이드에서 동시에 발사
            int done = 0;
            _activeVolleys.Clear();

            for (int i = 0; i < turrets.Length; i++)
            {
                var t = turrets[i];
                if (!t) { done++; continue; }
                var c = StartCoroutine(FireOne(t, () => done++));
                _activeVolleys.Add(c);
            }

            while (running && done < turrets.Length) yield return null;

            _activeVolleys.Clear();
        }
    }

    IEnumerator FireOne(ArrowTurret t, System.Action onDone)
    {
        yield return StartCoroutine(t.FireVolley());
        onDone?.Invoke();
    }
}
