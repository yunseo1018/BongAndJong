using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTrigger : MonoBehaviour
{
    [SerializeField] private EnemyPooler enemyPooler;
    [SerializeField] private StageManager StageManager;
    [SerializeField] private int enemyCase; // 0 = Melee, 1 = Range

    [Header("#Spawn Point")]
    public List<Transform> meleeSpawner = new List<Transform>();
    public List<Transform> rangeSpawner = new List<Transform>();
    public List<Transform> bigSpawner = new List<Transform>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            if (meleeSpawner != null)
            {
                for (int i = 0; i < meleeSpawner.Count; i++)
                {
                    enemyPooler.SpawnMelee(meleeSpawner[i]);
                }
            }

            if (rangeSpawner != null)
            {
                for (int i = 0; i < rangeSpawner.Count; i++)
                {
                    enemyPooler.SpawnRange(rangeSpawner[i]);
                }
            }

            if (bigSpawner != null)
            {
                for (int i = 0; i < bigSpawner.Count; i++)
                {
                    enemyPooler.SpawnMelee(bigSpawner[i]);
                }
            }

            //switch(enemyCase)
            //{
            //    case 0:
            //        for (int i = 0; i < meleeSpawner.Count; i++)
            //        {
            //            enemyPooler.SpawnMelee(meleeSpawner[i]);
            //        }
            //        break;
            //    case 1:
            //        for (int i = 0; i < rangeSpawner.Count; i++)
            //        {
            //            enemyPooler.SpawnRange(rangeSpawner[i]);
            //        }
            //        break;
            //    case 2:
            //        //#. 중간보스
            //        for (int i = 0; i < bigSpawner.Count; i++)
            //        {
            //            enemyPooler.SpawnRange(bigSpawner[i]);
            //        }
            //        break;
            //}


            Destroy(gameObject);
        }
    }
}
