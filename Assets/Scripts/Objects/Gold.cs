using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gold : MonoBehaviour
{
    [Header("# 골드 설정")]
    public Transform player;
    public int goldMinValue = 20;
    public int goldMaxValue = 50;
    public float goldDistance = 15f;

    Collider2D[] colls;
    Rigidbody2D rigid;
    bool isColl = false;

    void Awake()
    {
        Init();
    }

    void OnEnable()
    {
        StartCoroutine(DelayCollider());
        Invoke(nameof(GetGold), 10f);
    }

    void OnDisable()
    {
        foreach (Collider2D coll in colls)
            coll.enabled = false;

        isColl = false;
    }

    void Update()
    {
        PlayerDistance();
    }

    //#. 초기화
    void Init()
    {
        rigid = GetComponent<Rigidbody2D>();
        colls = GetComponentsInChildren<Collider2D>(true);
        player = PlayerManager.instance.player.gameObject.transform;

        foreach (Collider2D coll in colls)
            coll.enabled = false;
        isColl = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground") || collision.CompareTag("Floor"))
            rigid.velocity = new Vector2(0, rigid.velocity.y);

        if (!collision.CompareTag("Player") || !isColl)
            return;

        //#. 랜덤 골드 생성 
        GiveGold();
        PlayerManager.instance.objectPooler.GoldReturnToPool(gameObject);
    }

    //#. 플레이어랑 거리가 멀어졌을때. 할지 시간으로 할지 고민중
    void PlayerDistance()
    {
        if (player == null)
        {
            Debug.Log("플레이어 위치를 못찾음");
            return;
        }

        //#. goldDistance 이상 떨어지면 없어짐
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > goldDistance) 
        {
            //#. 랜덤 골드 생성 
            GiveGold();
            PlayerManager.instance.objectPooler.GoldReturnToPool(gameObject);
        }
    }


    //#. 점수 추가
    void GiveGold()
    {
        int goldValue = Random.Range(goldMinValue, goldMaxValue);

        // 집계기에서 골드 배율 가져오기
        float goldMul = RuntimeStatsAggregator.instance?.stats.mul.goldPer ?? 1f;

        // 최종 계산
        int finalGold = Mathf.RoundToInt(goldValue * goldMul);

        PlayerManager.instance.UpdateGlodUI(finalGold);
    }

    //#. 골드 수거
    public void GetGold()
    {
        if (gameObject.activeSelf)
        {
            PlayerManager.instance.objectPooler.GoldReturnToPool(gameObject);
            SoundManager.instance.SoundPlayer(SoundType.Gold);
            GiveGold();
        }
    }

    IEnumerator DelayCollider()
    {
        yield return new WaitForSeconds(0.8f);
        foreach (Collider2D coll in colls)
            coll.enabled = true;

        isColl = true;
    }


}
