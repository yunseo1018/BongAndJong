using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTrigger : MonoBehaviour
{
    [SerializeField] private EnemyPooler enemyPooler;
    [SerializeField] private StageManager StageManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            for (int i = 0; i < StageManager.stages[StageManager.stageIndex].enemySpawner.Count; i++)
            {
                enemyPooler.SpawnMelee(StageManager.stages[StageManager.stageIndex].enemySpawner[i]);
            }

            Destroy(gameObject);
        }
    }
}
