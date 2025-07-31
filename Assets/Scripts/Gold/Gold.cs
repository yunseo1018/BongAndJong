using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gold : MonoBehaviour
{
    [Header("골드 설정")]
    public Transform player;
    public int goldMinValue = 20;
    public int goldMaxValue = 50;
    public float goldDistance = 15f;

    Collider2D[] colls;
    bool isColl = false;

    void Awake()
    {
        colls = GetComponentsInChildren<Collider2D>();

        // 씬에서 Tag="Player" 로 설정한 오브젝트를 찾아서 할당
        var go = GameObject.FindGameObjectWithTag("Player");
        if (go != null)
            player = go.transform;

        foreach (Collider2D coll in colls)
            coll.enabled = false;
        isColl = false;
    }

    void OnEnable()
    {
        StartCoroutine(DelayCollider());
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || !isColl)
            return;

        //#. 랜덤 골드 생성 
        GiveGold();
        PlayerManager.instace.goldPooler.ReturnToPool(gameObject);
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
            PlayerManager.instace.goldPooler.ReturnToPool(gameObject);
        }
    }


    //#. 점수 추가
    void GiveGold()
    {
        int goldValue = Random.Range(goldMinValue, goldMaxValue);
        PlayerManager.instace.UpdateGlodUI(goldValue);
    }

    IEnumerator DelayCollider()
    {
        yield return new WaitForSeconds(0.8f);
        foreach (Collider2D coll in colls)
            coll.enabled = true;

        isColl = true;
    }
}
