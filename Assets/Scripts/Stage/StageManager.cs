using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    [System.Serializable]
    public class Stage
    {
        public GameObject stage;
        public List<Transform> enemySpawner = new List<Transform>();
        public Vector3 playerPos;
    }

    public Transform player;
    public List<Stage> stages;
    public int stageIndex = 0;

    public void NextStage(int curStageNum)
    {
        stageIndex++;
        stages[curStageNum].stage.SetActive(false);
        stages[stageIndex].stage.SetActive(true);
        player.position = Vector3.zero;
    }
}
