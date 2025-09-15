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

    //#. Melee ½ºÆù ÀÌÆåÆ®
    public void SpawnMelee(Transform transform)
    {
        GameObject meleeSpawn = spawnMeleePool.Dequeue();
        meleeSpawn.SetActive(true);
        meleeSpawn.transform.position = transform.position;

        //#. Melee »ý¼º
        SpawnEnemy spawn = meleeSpawn.GetComponent<SpawnEnemy>();
        spawn.EnemySpawn(0);
    }

    //#. Range ½ºÆù ÀÌÆåÆ®
    public void SpawnRange(Transform transform)
    {
        GameObject rangeSpawn = spawnRangePool.Dequeue();
        rangeSpawn.SetActive(true);
        rangeSpawn.transform.position = transform.position;

        //#. Range »ý¼º
        SpawnEnemy spawn = rangeSpawn.GetComponent<SpawnEnemy>();
        spawn.EnemySpawn(1);
    }

    //#. ½ºÆù ÀÌÆåÆ® ¹Ý³³(±ÙÁ¢)
    public void ReturnSpawnMelee(GameObject meleeSpawn)
    {
        meleeSpawn.SetActive(false);
        spawnMeleePool.Enqueue(meleeSpawn);
    }

    //#. ½ºÆù ÀÌÆåÆ® ¹Ý³³(¿ø°Å¸®)
    public void ReturnSpawnRange(GameObject rangeSpawn)
    {
        rangeSpawn.SetActive(false);
        spawnRangePool.Enqueue(rangeSpawn);
    }

    //#. Melee »ç¿ë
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
    }

    //#. Range »ç¿ë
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
    }

    //#. Melee ¹Ý³³
    public void ReturnMelee(GameObject melee)
    {
        melee.SetActive(false);
        meleePool.Enqueue(melee);
    }

    //#. Range ¹Ý³³
    public void ReturnRange(GameObject range)
    {
        range.SetActive(false);
        rangePool.Enqueue(range);
    }
}
