using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPooler : MonoBehaviour
{
    [Header("Settings")]
    public GameObject bulletPrefab;
    public GameObject bossBulletPrefab;
    public int initialPoolSize = 8;

    Queue<GameObject> bullet = new Queue<GameObject>();
    Queue<GameObject> bossBullet = new Queue<GameObject>();

    void Awake()
    {
        for(int  i = 0; i < initialPoolSize; i++)
        {
            var go = Instantiate(bulletPrefab, transform);
            go.SetActive(false);    // 비활성화 상태로 보관
            bullet.Enqueue(go);       // 큐에 넣어서 나중에 꺼낼 준비
        }

        for (int i = 0; i < initialPoolSize; i++)
        {
            var go = Instantiate(bossBulletPrefab, transform);
            go.SetActive(false);    // 비활성화 상태로 보관
            bossBullet.Enqueue(go);       // 큐에 넣어서 나중에 꺼낼 준비
        }
    }

    public void SpawnBullet(Vector3 position, int direction, float speed, float lifeTime)
    {
        GameObject go;

        if (bullet.Count > 0)
            go = bullet.Dequeue();
        else
            go = Instantiate(bulletPrefab, transform);


        //#. 위치, 회전 세팅
        go.transform.position = position;
        float angle = direction > 0 ? 180f : 0f;
        go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        go.SetActive(true);

        //#. 물리 세팅
        var rb = go.GetComponent<Rigidbody2D>();
        if(rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.velocity = Vector2.right * direction * speed;
        }

        StartCoroutine(ReturnAfterDelay(go, lifeTime));
    }

    public void SpawnBossBullet(Vector3 position, int direction, float speed, float lifeTime)
    {
        GameObject go;

        if (bullet.Count > 0)
            go = bossBullet.Dequeue();
        else
            go = Instantiate(bossBulletPrefab, transform);


        //#. 위치, 회전 세팅
        go.transform.position = position;
        float angle = direction > 0 ? 180f : 0f;
        go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        go.SetActive(true);

        //#. 물리 세팅
        var rb = go.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.velocity = Vector2.right * direction * speed;
        }

        StartCoroutine(BossReturnAfterDelay(go, lifeTime));
    }

    IEnumerator ReturnAfterDelay(GameObject go, float delay)
    {
        yield return new WaitForSeconds(delay + 2);
        ReturnToPool(go);
    }

    IEnumerator BossReturnAfterDelay(GameObject go, float delay)
    {
        yield return new WaitForSeconds(delay + 2);
        BossReturnToPool(go);
    }


    //#.반납
    public void BossReturnToPool(GameObject go)
    {
        go.SetActive(false);
        bossBullet.Enqueue(go);
    }

    //#.반납
    public void ReturnToPool(GameObject go)
    {
        go.SetActive(false);
        bullet.Enqueue(go);
    }
}
