using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    [Header("GoldPool Settings")]
    public GameObject goldPrefab;
    public int goldPoolSize = 20;

    [Header("postion Settings")]
    public GameObject postionPrefab;
    public int postionPoolSize = 10;

    //public float goldLifeTime = 10f;

    // 1) 실제 풀 저장소: 사용 가능한 오브젝트를 보관
    Queue<GameObject> poolGold = new Queue<GameObject>();
    Queue<GameObject> poolPostion = new Queue<GameObject>();


    void Awake()
    {
        Invoke(nameof(Init), 0.1f);
    }

    void Init()
    {
        // 2) 풀 미리 생성 (Prewarm)
        for (int i = 0; i < goldPoolSize; i++)
        {
            var go = Instantiate(goldPrefab, transform);
            go.SetActive(false);    // 비활성화 상태로 보관
            poolGold.Enqueue(go);       // 큐에 넣어서 나중에 꺼낼 준비
        }

        for (int i = 0; i < postionPoolSize; i++)
        {
            var go = Instantiate(postionPrefab, transform);
            go.SetActive(false);    // 비활성화 상태로 보관
            poolPostion.Enqueue(go);       // 큐에 넣어서 나중에 꺼낼 준비
        }
    }

    //#. 골드 생성
    public void GoldSpawn(Vector3 position, Vector2 force)
    {
        GameObject go;

        // 3) 풀에 남은 게 있으면 꺼내서, 없으면 새로 생성
        //#. Dequeue : 큐의 앞쪽(가장 먼저 들어온)아이템을 꺼내서 반환하고, 그자리에서 제거
        if (poolGold.Count > 0)
            go = poolGold.Dequeue();
        else
            go = Instantiate(goldPrefab, transform);

        // 4) 위치·회전 초기화
        go.transform.position = position;
        go.transform.rotation = Quaternion.identity;
        go.SetActive(true);

        // 5) 물리(프리팹에 Rigidbody2D가 있으면)
        var rb = go.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;    // 이전 속도 초기화
            rb.AddForce(force, ForceMode2D.Impulse);
        }
    }


    //#. 골드 반납
    public void GoldReturnToPool(GameObject go)
    {
        //#. Enqueue : 큐의 뒤쪽(마지막)에 추가 
        go.SetActive(false);
        poolGold.Enqueue(go);
    }

    //#. 포션 생성
    public void PostionSpawn(Vector3 position, Vector2 force)
    {
        GameObject go;

        // 3) 풀에 남은 게 있으면 꺼내서, 없으면 새로 생성
        //#. Dequeue : 큐의 앞쪽(가장 먼저 들어온)아이템을 꺼내서 반환하고, 그자리에서 제거
        if (poolGold.Count > 0)
            go = poolPostion.Dequeue();
        else
            go = Instantiate(postionPrefab, transform);

        // 4) 위치·회전 초기화
        go.transform.position = position;
        go.transform.rotation = Quaternion.identity;
        go.SetActive(true);

        // 5) 물리(프리팹에 Rigidbody2D가 있으면)
        var rb = go.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;    // 이전 속도 초기화
            rb.AddForce(force, ForceMode2D.Impulse);
        }
    }

    //#. 포션 반납
    public void PostionReturnToPool(GameObject go)
    {
        //#. Enqueue : 큐의 뒤쪽(마지막)에 추가 
        go.SetActive(false);
        poolPostion.Enqueue(go);
    }

    // 8) 일정 시간 기다렸다가 자동 반납
    /*IEnumerator ReturnAfterDelay(GameObject go)
    {
        yield return new WaitForSeconds(goldLifeTime);
        ReturnToPool(go);
    }*/
}
