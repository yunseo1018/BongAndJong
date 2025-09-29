using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal.Profiling.Memory.Experimental.FileFormat;
using UnityEngine;



[System.Serializable]
public class WaveSet
{
    [Header("Counts (한 쪽 기준)")]
    public int melee = 0;
    public int range = 0;
    public int big = 0;

    [Header("스폰 템포")]
    public float spacing = 0.1f;      // 한 마리씩 간격

    [Header("옵션")]
    public float chaseRangeOverride = 100f; // 스폰 직후 추격범위 강제

    public int TotalPerSide => Mathf.Max(0, melee) + Mathf.Max(0, range) + Mathf.Max(0, big);
}


public enum EnemyType { Melee, Range, Big }

public class EnemyWaveSpawner : MonoBehaviour
{
    [Header("Pooler & Spawn Points")]
    public EnemyPooler pooler;
    public Transform leftSpawn;
    public Transform rightSpawn;

    [Header("웨이브 레시피(한 쪽 기준)")]
    public List<WaveSet> waveSets = new List<WaveSet>();

    [Header("디버그")]
    public bool pickRandom = true;
    public int fixedIndex = 0;

    Coroutine running;

    /// <summary>
    /// 웨이브를 시작하고, "이번 웨이브 총 마릿수(좌+우)"를 즉시 리턴.
    /// 좌/우는 동타이밍으로, 순서는 Melee → Range → Big.
    /// </summary>
    public int SpawnWave()
    {
        if (running != null) StopCoroutine(running);

        var set = SelectSet();
        int total = set.TotalPerSide * 2; // 양쪽 합

        running = StartCoroutine(SpawnRoutine(set));
        return total;
    }

    WaveSet SelectSet()
    {
        if (waveSets == null || waveSets.Count == 0)
        {
            Debug.LogWarning("[EnemyWaveSpawner] waveSets 비어있음");
            return new WaveSet();
        }
        if (pickRandom)
        {
            int idx = Random.Range(0, waveSets.Count);
            return waveSets[idx];
        }
        else
        {
            int idx = Mathf.Clamp(fixedIndex, 0, waveSets.Count - 1);
            return waveSets[idx];
        }
    }

    IEnumerator SpawnRoutine(WaveSet set)
    {
        // 1) Melee
        for (int i = 0; i < set.melee; i++)
        {
            SpawnPair(EnemyType.Melee);
            yield return new WaitForSeconds(set.spacing);
        }
        // 2) Range
        for (int i = 0; i < set.range; i++)
        {
            SpawnPair(EnemyType.Range);
            yield return new WaitForSeconds(set.spacing);
        }
        // 3) Big
        for (int i = 0; i < set.big; i++)
        {
            SpawnPair(EnemyType.Big);
            yield return new WaitForSeconds(set.spacing);
        }

        running = null;
    }

    void SpawnPair(EnemyType t)
    {
        if (!pooler) { Debug.LogWarning("[EnemyWaveSpawner] pooler 없음"); return; }
        if (leftSpawn) SpawnOne(t, leftSpawn);
        if (rightSpawn) SpawnOne(t, rightSpawn);
    }

    void SpawnOne(EnemyType t, Transform at)
    {
        switch (t)
        {
            case EnemyType.Melee: pooler.SpawnMelee(at); break;
            case EnemyType.Range: pooler.SpawnRange(at); break;
            case EnemyType.Big: pooler.SpawnBig(at); break;
        }
    }
}