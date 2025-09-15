using Cinemachine;
using System;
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
    public GameObject coiceStage;
    public List<Stage> goldStage = new List<Stage>();
    public List<Stage> itemStage = new List<Stage>();
    //# 상점, 보스 스테이지 들어가기전, 문 하나만 있는 스테이지
    public List<Stage> shopAgo = new List<Stage>(); 
    public List<Stage> shopStage = new List<Stage>();
    public Stage finalStage = new Stage();
    public int stageIndex = 0;
    int shopVisit = 0;

    void Awake()
    {
        //#. 랜덤으로 스테이지 섞기
        //ShuffleInSync(goldStage, itemStage);
    }

    public void NextStage(int doorIndex)
    {
        //#. 플레이어 킬 수 초기화
        PlayerManager.instace.killCount = 0;

        //#. 로비
        if (stageIndex < 0)
        {
            //로비 0 포함해서 다음스테이지 + 1 추가
            coiceStage.SetActive(false);
        }
        //#. Default
        else
        {
            //#. 현재 스테이지 비활성화.
            goldStage[stageIndex].stage.SetActive(false);
            itemStage[stageIndex].stage.SetActive(false);
        }

        //#. 상점
        if (stageIndex == 7 || stageIndex == 14)
        {
            //#. 다음 스테이지 활성화
            shopStage[shopVisit].stage.SetActive(true);

            player.transform.position = shopStage[shopVisit].playerPos;

            //카메라 경계선
            confiner.m_BoundingShape2D = shopStage[shopVisit].coll;
            
            //#. 상점 방문 횟수
            shopVisit++;
            // 스테이지 UP
            stageIndex++;

            confiner.InvalidateCache();

            // 카메라 댐핑 잠깐 꺼주기
            StartCoroutine(ResetCameraDamping());

            return;
        }

        //#. 파이널 스테이지
        if (stageIndex == 15)
        {
            //#. 다음 스테이지 활성화
            finalStage.stage.SetActive(true);

            player.transform.position = finalStage.playerPos;

            //카메라 경계선
            confiner.m_BoundingShape2D = finalStage.coll;

            // 스테이지 UP
            stageIndex++;

            confiner.InvalidateCache();

            // 카메라 댐핑 잠깐 꺼주기
            StartCoroutine(ResetCameraDamping());

            return;
        }

        // 스테이지 UP
        stageIndex++;

        //#. 골드, 아이템 스테이지 판단
        switch (doorIndex)
        {
            case 0:
                Debug.Log("골드 스테이지");

                //#. 다음 스테이지 활성화
                goldStage[stageIndex].stage.SetActive(true);

                player.transform.position = goldStage[stageIndex].playerPos;

                //카메라 경계선
                confiner.m_BoundingShape2D = goldStage[stageIndex].coll;
                break;
            case 1:
                Debug.Log("아이템 스테이지");

                //#. 다음 스테이지 활성화
                itemStage[stageIndex].stage.SetActive(true);

                player.transform.position = itemStage[stageIndex].playerPos;

                //카메라 경계선
                confiner.m_BoundingShape2D = itemStage[stageIndex].coll;
                break;
        }
        
        confiner.InvalidateCache();

        // 카메라 댐핑 잠깐 꺼주기
        StartCoroutine(ResetCameraDamping());
    }

    //#. 스테이지 셔플
    public void ShuffleInSync<T1, T2>(IList<T1> a, IList<T2> b, int? seed = null)
    {
        if (a.Count != b.Count)
            throw new ArgumentException("두 리스트의 길이가 같아야 합니다.");

        var rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();

        for (int i = a.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1); // 0..i

            // a, b에 같은 스왑 적용
            (a[i], a[j]) = (a[j], a[i]);
            (b[i], b[j]) = (b[j], b[i]);
        }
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
