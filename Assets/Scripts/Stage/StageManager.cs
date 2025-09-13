using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    [System.Serializable]
    public class Stage
    {
        public GameObject stage;
        public Collider2D coll;
        public List<Transform> enemySpawner = new List<Transform>();
        public Vector3 playerPos;
        public int curStageKill;
    }

    [Header("Camera")]
    public CinemachineConfiner2D confiner;
    public CinemachineVirtualCamera vCam;

    [Header("Player")]
    public Player player;

    [Header("Enemys")]
    public GameObject meleeEnemy;
    public GameObject rangeEnemy;

    [Header("Stage")]
    public List<Stage> stages = new List<Stage>();
    public List<Stage> stages2 = new List<Stage>();
    public int stageIndex = 0;

    public void NextStage(int curStageNum, int doorIndex)
    {
        //#. 플레이어 킬 수 초기화
        PlayerManager.instace.killCount = 0;

        //#. 현재 스테이지 비활성화.
        stages[curStageNum].stage.SetActive(false);

        //#. 골드, 아이템 스테이지 판단
        switch (doorIndex)
        {
            case 0:
                Debug.Log("골드 스테이지");
                break;
            case 1:
                Debug.Log("아이템 스테이지");
                break;
        }

        // 스테이지 UP
        stageIndex++;

        //#. 다음 스테이지 활성화
        stages[stageIndex].stage.SetActive(true);
        player.transform.position = stages[stageIndex].playerPos;

        //카메라 경계선
        confiner.m_BoundingShape2D = stages[stageIndex].coll;
        confiner.InvalidateCache();

        // 카메라 댐핑 잠깐 꺼주기
        StartCoroutine(ResetCameraDamping());
    }

    private IEnumerator ResetCameraDamping()
    {
        // 카메라 Body(FramingTransposer)에 접근
        var transposer = vCam.GetCinemachineComponent<CinemachineFramingTransposer>();
        if (transposer == null) yield break;

        float prevXDamping = transposer.m_XDamping;
        float prevYDamping = transposer.m_YDamping;

        // 댐핑을 0으로 → 즉시 따라가도록
        transposer.m_XDamping = 0f;
        transposer.m_YDamping = 0f;

        // 한 프레임 기다렸다가
        yield return null;

        // 원래 값 복원
        transposer.m_XDamping = prevXDamping;
        transposer.m_YDamping = prevYDamping;
    }
}
