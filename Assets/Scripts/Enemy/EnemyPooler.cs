using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPooler : MonoBehaviour
{
    [Header("Enemys")]
    [SerializeField] private int enemyCount = 15;
    [SerializeField] private GameObject meleeEnemy;
    [SerializeField] private GameObject rangeEnemy;
    [SerializeField] private GameObject bigEnemy;

    private Queue<GameObject> meleePool = new Queue<GameObject>();
    private Queue<GameObject> rangePool = new Queue<GameObject>();
    private Queue<GameObject> bigPool = new Queue<GameObject>();

    [Header("Spawns")]
    [SerializeField] private GameObject spawnMelee;
    [SerializeField] private GameObject spawnRange;
    [SerializeField] private GameObject spawnBig;

    private Queue<GameObject> spawnMeleePool = new Queue<GameObject>();
    private Queue<GameObject> spawnRangePool = new Queue<GameObject>();
    private Queue<GameObject> spawnBigPool = new Queue<GameObject>();

    [Header("Boss Room Aggro Override")]
    public StageManager stageManager;
    public float bossChaseRange = 100f;

    void Start()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            //#. Melee
            GameObject melee = Instantiate(meleeEnemy, gameObject.transform);
            melee.SetActive(false);
            meleePool.Enqueue(melee);

            //#. Melee Spawn
            GameObject meleeSpawn = Instantiate(spawnMelee, gameObject.transform);
            meleeSpawn.SetActive(false);
            spawnMeleePool.Enqueue(meleeSpawn);
        }

        for (int i = 0; i < enemyCount; i++)
        {
            //#. Range
            GameObject range = Instantiate(rangeEnemy, gameObject.transform);
            range.SetActive(false);
            rangePool.Enqueue(range);

            //#. Spawn Range
            GameObject rangeSpawn = Instantiate(spawnRange, gameObject.transform);
            rangeSpawn.SetActive(false);
            spawnRangePool.Enqueue(rangeSpawn);
        }

        for (int i = 0; i < enemyCount; i++)
        {
            //#. Big
            GameObject big = Instantiate(bigEnemy, gameObject.transform);
            big.SetActive(false);
            bigPool.Enqueue(big);

            //#. Spawn Big
            GameObject bigSpawn = Instantiate(spawnBig, gameObject.transform);
            bigSpawn.SetActive(false);
            spawnBigPool.Enqueue(bigSpawn);
        }
    }

    //#. Melee 스폰 이펙트
    public void SpawnMelee(Transform transform)
    {
        GameObject meleeSpawn;

        if (spawnMeleePool.Count > 0)
            meleeSpawn = spawnMeleePool.Dequeue();
        else
            meleeSpawn = Instantiate(spawnMelee, gameObject.transform);

        meleeSpawn.SetActive(true);
        meleeSpawn.transform.position = transform.position;

        //#. Melee 생성
        SpawnEnemy spawn = meleeSpawn.GetComponent<SpawnEnemy>();
        spawn.EnemySpawn(0);
    }

    //#. Range 스폰 이펙트
    public void SpawnRange(Transform transform)
    {
        GameObject rangeSpawn;

        if (spawnRangePool.Count > 0)
            rangeSpawn = spawnRangePool.Dequeue();
        else
            rangeSpawn = Instantiate(spawnRange, gameObject.transform);

        rangeSpawn.SetActive(true);
        rangeSpawn.transform.position = transform.position;

        //#. Range 생성
        SpawnEnemy spawn = rangeSpawn.GetComponent<SpawnEnemy>();
        spawn.EnemySpawn(1);
    }

    //#. Big 스폰 이펙트
    public void SpawnBig(Transform transform)
    {
        GameObject bigSpawn;

        if (spawnBigPool.Count > 0)
            bigSpawn = spawnBigPool.Dequeue();
        else
            bigSpawn = Instantiate(spawnBig, gameObject.transform);

        bigSpawn.SetActive(true);
        bigSpawn.transform.position = transform.position;

        //#. Range 생성
        SpawnEnemy spawn = bigSpawn.GetComponent<SpawnEnemy>();
        spawn.EnemySpawn(2);
    }

    //#. 스폰 이펙트 반납(근접)
    public void ReturnSpawnMelee(GameObject meleeSpawn)
    {
        meleeSpawn.SetActive(false);
        spawnMeleePool.Enqueue(meleeSpawn);
    }

    //#. 스폰 이펙트 반납(원거리)
    public void ReturnSpawnRange(GameObject rangeSpawn)
    {
        rangeSpawn.SetActive(false);
        spawnRangePool.Enqueue(rangeSpawn);
    }

    //#. 스폰 이펙트 반납(중간보스)
    public void ReturnSpawnBig(GameObject bigSpawn)
    {
        bigSpawn.SetActive(false);
        spawnBigPool.Enqueue(bigSpawn);
    }

    //#. Melee 사용
    public void UseMelee(Transform transform)
    {
        GameObject melee;

        if (meleePool.Count > 0)
            melee = meleePool.Dequeue();
        else
            melee = Instantiate(meleeEnemy, gameObject.transform);

        melee.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        melee.SetActive(true);
        melee.transform.position = transform.position;

        ApplyChaseOverride(melee);
    }

    //#. Range 사용
    public void UseRange(Transform transform)
    {
        GameObject range;
        
        if(rangePool.Count > 0)
            range = rangePool.Dequeue();
        else
            range = Instantiate(rangeEnemy, gameObject.transform);

        range.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        range.SetActive(true);
        range.transform.position = transform.position;

        ApplyChaseOverride(range);
    }

    public void UseBig(Transform transform)
    {
        GameObject big;

        if (bigPool.Count > 0)
            big = bigPool.Dequeue();
        else
            big = Instantiate(bigEnemy, gameObject.transform);

        big.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        big.SetActive(true);
        big.transform.position = transform.position;

        ApplyChaseOverride(big);
    }

    //#. Melee 반납
    public void ReturnMelee(GameObject melee)
    {
        melee.SetActive(false);
        meleePool.Enqueue(melee);
    }

    //#. Range 반납
    public void ReturnRange(GameObject range)
    {
        range.SetActive(false);
        rangePool.Enqueue(range);
    }

    //#. Big 반납
    public void ReturnBig(GameObject big)
    {
        big.SetActive(false);
        bigPool.Enqueue(big);
    }

    void ApplyChaseOverride(GameObject go)
    {
        if (stageManager.stageIndex < 15) return;

        // 각 AI에 존재하는 chaseRange를 간단히 세팅
        var m = go.GetComponent<MeleeEnemyAI>(); if (m) m.chaseRange = bossChaseRange;
        var r = go.GetComponent<RangeEnemyAI>(); if (r) r.chaseRange = bossChaseRange;
        var b = go.GetComponent<BigEnemyAI>(); if (b) b.chaseRange = bossChaseRange;
    }

}
