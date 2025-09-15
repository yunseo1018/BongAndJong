using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTrigger : MonoBehaviour
{
    [SerializeField] private EnemyPooler enemyPooler;
    [SerializeField] private StageManager StageManager;
    [SerializeField] private int enemyCase; // 0 = Melee, 1 = Range

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            for (int i = 0; i < StageManager.goldStage[StageManager.stageIndex].enemySpawner.Count; i++)
            {
                switch(enemyCase)
                {
                    case 0:
                        enemyPooler.SpawnMelee(StageManager.goldStage[StageManager.stageIndex].enemySpawner[i]);
                        break;
                    case 1:
                        enemyPooler.SpawnRange(StageManager.goldStage[StageManager.stageIndex].enemySpawner[i]);
                        break;
                }
            }

            Destroy(gameObject);
        }
    }
}
