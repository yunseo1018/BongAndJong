using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    [System.Serializable]
    public class Stage
    {
        public GameObject stage;
        public Collider2D coll;
        public List<Transform> meleeSpawner = new List<Transform>();
        public List<Transform> rangeSpawner = new List<Transform>();
        public List<Transform> bigSpawner = new List<Transform>();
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
    public EnemyPooler enemyPooler;

    [Header("# Coice Stage")]
    public GameObject coiceStage;

    [Header("# Default Stage")]
    public List<Stage> goldStage = new List<Stage>();
    public List<Stage> itemStage = new List<Stage>();

    [Header("# 상점 들어가기전 스테이지")]
    //# 상점, 보스 스테이지 들어가기전, 문 하나만 있는 스테이지
    public List<Stage> shopAgo_1 = new List<Stage>();
    public List<Stage> shopAgo_2 = new List<Stage>();

    [Header("# Shop Stage")]
    public List<Stage> shopStage = new List<Stage>();

    [Header("# Final Stage")]
    public Stage finalStage = new Stage();

    [Header("# StageIndex")]
    public int stageIndex = 0;
    int shopVisit = 0;
    int doorKind = 0;

    void Awake()
    {
        //#. 랜덤으로 스테이지 섞기
        ShuffleInSync(goldStage, itemStage);
    }

    public void NextStage(int doorIndex)
    {
        doorKind = doorIndex;

        //#. 플레이어 킬 수 초기화
        PlayerManager.instance.killCount = 0;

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
            
            for(int i = 0; i < 2; i++)
            {
                shopAgo_1[i].stage.SetActive(false);
                shopAgo_2[i].stage.SetActive(false);
                shopStage[i].stage.SetActive(false);
            }
        }

        // 스테이지 UP
        stageIndex++;

        /*if (stageIndex == 7 || stageIndex == 14)
        {
            //#. 다음 스테이지 활성화
            shopStage[shopVisit].stage.SetActive(true);

            player.transform.position = shopStage[shopVisit].playerPos;

            //카메라 경계선
            confiner.m_BoundingShape2D = shopStage[shopVisit].coll;
            
            //#. 상점 방문 횟수
            shopVisit++;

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
        }*/

        
        //#. 골드, 아이템 스테이지 판단
        switch (doorIndex)
        {
            case 0: //#. 골드 스테이지
                if (stageIndex == 6)
                {
                    shopAgo_1[0].stage.SetActive(true);

                    player.transform.position = shopAgo_1[0].playerPos;

                    confiner.m_BoundingShape2D = shopAgo_1[0].coll;
                    return;
                }

                if (stageIndex == 13)
                {
                    shopAgo_2[0].stage.SetActive(true);

                    player.transform.position = shopAgo_2[0].playerPos;

                    confiner.m_BoundingShape2D = shopAgo_2[0].coll;
                    return;
                }

                //#. 다음 스테이지 활성화
                goldStage[stageIndex].stage.SetActive(true);

                //#. 플레이어 위치 초기화
                player.transform.position = goldStage[stageIndex].playerPos;

                //카메라 경계선
                confiner.m_BoundingShape2D = goldStage[stageIndex].coll;
                break;
            case 1: //#. 아이템 스테이지
                if (stageIndex == 6)
                {
                    shopAgo_1[1].stage.SetActive(true);

                    player.transform.position = shopAgo_1[1].playerPos;

                    confiner.m_BoundingShape2D = shopAgo_1[1].coll;
                    
                    return;
                }

                if (stageIndex == 13)
                {
                    shopAgo_2[1].stage.SetActive(true);

                    player.transform.position = shopAgo_2[1].playerPos;

                    confiner.m_BoundingShape2D = shopAgo_2[1].coll;
                    
                    return;
                }

                //#. 다음 스테이지 활성화
                itemStage[stageIndex].stage.SetActive(true);

                //#. 플레이어 위치 초기화
                player.transform.position = itemStage[stageIndex].playerPos;

                //카메라 경계선
                confiner.m_BoundingShape2D = itemStage[stageIndex].coll;
                break;
            case 2: //#. 상점 스테이지

                //#. 다음 스테이지 활성화
                shopStage[shopVisit].stage.SetActive(true);

                player.transform.position = shopStage[shopVisit].playerPos;

                //카메라 경계선
                confiner.m_BoundingShape2D = shopStage[shopVisit].coll;

                //#. 상점 방문 횟수
                shopVisit++;

                confiner.InvalidateCache();

                // 카메라 댐핑 잠깐 꺼주기
                StartCoroutine(ResetCameraDamping());
                break;
            case 3: //#. 파이널 스테이지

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
                break;
        }
        
        confiner.InvalidateCache();

        // 카메라 댐핑 잠깐 꺼주기
        StartCoroutine(ResetCameraDamping());
    }

    //#. 적 스폰
    public void EnemySpawn()
    {
        //#. 해당 문별(골드, 아이템)
        switch (doorKind)
        {
            case 0:
                //#. 골드 스테이지 적 스폰
                //#. Shop Ago
                if (stageIndex == 6)
                {
                    Debug.Log("1스테이지 상점 AGO");
                    for (int i = 0; i < shopAgo_1[0].meleeSpawner.Count; i++)
                        enemyPooler.SpawnMelee(shopAgo_1[0].meleeSpawner[i]);
                    for (int i = 0; i < shopAgo_1[0].rangeSpawner.Count; i++)
                        enemyPooler.SpawnRange(shopAgo_1[0].rangeSpawner[i]);
                    return;
                }
                //#. Shop Ago
                if (stageIndex == 13)
                {
                    Debug.Log("2스테이지 상점 AGO");
                    for (int i = 0; i < shopAgo_2[0].meleeSpawner.Count; i++)
                        enemyPooler.SpawnMelee(shopAgo_2[0].meleeSpawner[i]);
                    for (int i = 0; i < shopAgo_2[0].rangeSpawner.Count; i++)
                        enemyPooler.SpawnRange(shopAgo_2[0].rangeSpawner[i]);

                    if (stageIndex >= 7)
                    {
                        //#. 중간보스 스폰
                        for (int i = 0; i < shopAgo_2[0].bigSpawner.Count; i++)
                            enemyPooler.SpawnBig(shopAgo_2[0].bigSpawner[i]);
                    }
                    return;
                }

                //#. Basic
                for (int i = 0; i < goldStage[stageIndex].meleeSpawner.Count; i++)
                    enemyPooler.SpawnMelee(goldStage[stageIndex].meleeSpawner[i]);
                for (int i = 0; i < goldStage[stageIndex].rangeSpawner.Count; i++)
                    enemyPooler.SpawnRange(goldStage[stageIndex].rangeSpawner[i]);

                if (stageIndex >= 7)
                {
                    //#. 중간보스 스폰
                    for (int i = 0; i < itemStage[stageIndex].bigSpawner.Count; i++)
                        enemyPooler.SpawnBig(itemStage[stageIndex].bigSpawner[i]);
                }
                break;
            case 1:
                //#. 아이템 스테이지 적 스폰
                //#. Shop Ago
                if (stageIndex == 6)
                {
                    Debug.Log("1스테이지 상점 AGO");
                    for (int i = 0; i < shopAgo_1[1].meleeSpawner.Count; i++)
                        enemyPooler.SpawnMelee(shopAgo_1[1].meleeSpawner[i]);
                    for (int i = 0; i < shopAgo_1[1].rangeSpawner.Count; i++)
                        enemyPooler.SpawnRange(shopAgo_1[1].rangeSpawner[i]);
                    return;
                }
                //#. Shop Ago
                if (stageIndex == 13)
                {
                    Debug.Log("2스테이지 상점 AGO");
                    for (int i = 0; i < shopAgo_2[1].meleeSpawner.Count; i++)
                        enemyPooler.SpawnMelee(shopAgo_2[1].meleeSpawner[i]);
                    for (int i = 0; i < shopAgo_2[1].rangeSpawner.Count; i++)
                        enemyPooler.SpawnRange(shopAgo_2[1].rangeSpawner[i]);

                    if (stageIndex >= 7)
                    {
                        //#. 중간보스 스폰
                        for (int i = 0; i < shopAgo_2[1].bigSpawner.Count; i++)
                            enemyPooler.SpawnBig(shopAgo_2[1].bigSpawner[i]);
                    }
                    return;
                }

                //#. Basic
                for (int i = 0; i < itemStage[stageIndex].meleeSpawner.Count; i++)
                    enemyPooler.SpawnMelee(itemStage[stageIndex].meleeSpawner[i]);
                for (int i = 0; i < itemStage[stageIndex].rangeSpawner.Count; i++)
                    enemyPooler.SpawnRange(itemStage[stageIndex].rangeSpawner[i]);

                if (stageIndex >= 7)
                {
                    //#. 중간보스 스폰
                    for (int i = 0; i < itemStage[stageIndex].bigSpawner.Count; i++)
                        enemyPooler.SpawnBig(itemStage[stageIndex].bigSpawner[i]);
                }
                break;
            default:
                Debug.Log("상점 or 파이널");
                break;
        }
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
