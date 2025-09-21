using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{
    [SerializeField] private float spawnTime = 1f;
    //[SerializeField] private int spawnNum = 0;
    public EnemyPooler enemyPooler;
    ParticleSystem[] particleSystems;

    void Awake()
    {
        particleSystems = GetComponentsInChildren<ParticleSystem>();
        enemyPooler = GetComponentInParent<EnemyPooler>();
    }

    void OnEnable()
    {
        //#. 파티클 Play
        foreach (var p in particleSystems)
        {
            p.Play();
        }
    }

    public void EnemySpawn(int enemyNum)
    {
        StartCoroutine(Spawn(enemyNum));
    }

    //#. 적 생성 
    IEnumerator Spawn(int spawnNum)
    {
        yield return new WaitForSeconds(spawnTime);
        switch(spawnNum)
        {
            case 0: 
                //#. 근접
                enemyPooler.UseMelee(gameObject.transform);

                //#. 스폰 이펙트 반납
                enemyPooler.ReturnSpawnMelee(gameObject);
                break;
            case 1: 
                //#. 원거리
                enemyPooler.UseRange(gameObject.transform);

                //#. 스폰 이펙트 반납
                enemyPooler.ReturnSpawnRange(gameObject);
                break;
            case 2:
                //#. 중간보스
                enemyPooler.UseBig(gameObject.transform);

                //#. 스폰 이펙트 반납
                enemyPooler.ReturnSpawnBig(gameObject);
                break;
        }
    }

    void OnDisable()
    {
        //#. 파티클 Stop
        foreach (var p in particleSystems)
        {
            p.Stop();
        }
    }
}
