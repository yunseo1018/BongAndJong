using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gold : MonoBehaviour
{
    [Header("# 골드 설정")]
    public Transform player;
    public int goldMinValue = 20;
    public int goldMaxValue = 50;

    Collider2D coll;
    Rigidbody2D rigid;

    void Awake()
    {
        Init();
    }

    void OnEnable()
    {
        coll.enabled = true;
        Invoke(nameof(GetGold), 2f);
    }

    void OnDisable()
    {
        coll.enabled = false; 
    }


    //#. 초기화
    void Init()
    {
        rigid = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        player = PlayerManager.instance.player.gameObject.transform;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Floor"))
            rigid.velocity = new Vector2(0, rigid.velocity.y);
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
            //SoundManager.instance.SoundPlayer(SoundType.Gold);
            GiveGold();
        }
    }
}
