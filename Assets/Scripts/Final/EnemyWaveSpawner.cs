using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWaveSpawner : MonoBehaviour
{
    [Tooltip("한 웨이브에 사용할 스폰 포인트들(SpawnEnemy 컴포넌트)")]
    public SpawnEnemy[] spawnPoints;

    [Header("Wave")]
    public float waveInterval = 20f; // 다음 웨이브까지 대기 시간

    public void SpawnWave(int enemyTypePerPoint = 0)
    {
        if (spawnPoints == null) return;
        foreach (var s in spawnPoints)
        {
            if (!s) continue;
            s.EnemySpawn(enemyTypePerPoint); // 0=근접, 1=원거리, 2=중간보스 등 네 규칙
        }
    }
}
