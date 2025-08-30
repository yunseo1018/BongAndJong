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

    private Queue<GameObject> meleePool = new Queue<GameObject>();
    private Queue<GameObject> rangePool = new Queue<GameObject>();

    [Header("Spawns")]
    [SerializeField] private GameObject spawnMelee;
    [SerializeField] private GameObject spawnRange;

    private Queue<GameObject> spawnMeleePool = new Queue<GameObject>();
    private Queue<GameObject> spawnRangePool = new Queue<GameObject>();

    void Start()
    {
        for(int i = 0; i < enemyCount; i++)
        {
            //#. Melee
            GameObject melee = Instantiate(meleeEnemy, gameObject.transform);
            melee.SetActive(false);
            meleePool.Enqueue(melee);

            //#. Melee Spawn
            GameObject meleeSpawn = Instantiate(spawnMelee, gameObject.transform);
            meleeSpawn.SetActive(false);
            spawnMeleePool.Enqueue(meleeSpawn);

            //#. Range
            GameObject range = Instantiate(rangeEnemy, gameObject.transform);
            range.SetActive(false);
            rangePool.Enqueue(range);

            //#. Spawn Range
            GameObject rangeSpawn = Instantiate(spawnRange, gameObject.transform);
            rangeSpawn.SetActive(false);
            spawnRangePool.Enqueue(rangeSpawn);
        }
    }

    //#. 근접 스폰 이펙트
    public void SpawnMelee(Transform transform)
    {
        GameObject meleeSpawn = spawnMeleePool.Dequeue();
        meleeSpawn.SetActive(true);
        meleeSpawn.transform.position = transform.position;

        //#. 근접 생성
        SpawnEnemy spawn = meleeSpawn.GetComponent<SpawnEnemy>();
        spawn.EnemySpawn(0);
    }

    //#. 원거리 스폰 이펙트
    public void SpawnRange(Transform transform)
    {
        GameObject rangeSpawn = spawnRangePool.Dequeue();
        rangeSpawn.SetActive(true);
        rangeSpawn.transform.position = transform.position;

        //#. 원거리 생성
        SpawnEnemy spawn = rangeSpawn.GetComponent<SpawnEnemy>();
        spawn.EnemySpawn(1);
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

    //#. 근접 사용
    public void UseMelee(Transform transform)
    {
        GameObject melee = meleePool.Dequeue();
        melee.SetActive(true);
        melee.transform.position = transform.position;
    }

    //#. 원거리 사용
    public void UseRange(Transform transform)
    {
        GameObject range = rangePool.Dequeue();
        range.SetActive(true);
        range.transform.position = transform.position;
    }

    //#. 근접 반납
    public void ReturnMelee(GameObject melee)
    {
        melee.SetActive(false);
        meleePool.Enqueue(melee);
    }

    //#. 원거리 반납
    public void ReturnRange(GameObject range)
    {
        range.SetActive(false);
        rangePool.Enqueue(range);
    }
}
