using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPooler : MonoBehaviour
{
    public static BulletPooler instance {  get; private set; }

    [Header("Settings")]
    public GameObject bulletPrefab;
    public int initialPoolSize = 8;

    Queue<GameObject> bullet = new Queue<GameObject>();

    void Awake()
    {
        if(instance == null) instance = this;
        else
        {
            Destroy(instance);
            return;
        }


        for(int  i = 0; i < initialPoolSize; i++)
        {
            var go = Instantiate(bulletPrefab, transform);
            go.SetActive(false);    // 비활성화 상태로 보관
            bullet.Enqueue(go);       // 큐에 넣어서 나중에 꺼낼 준비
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
        float angle = direction > 0 ? -90f : 90f;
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

    IEnumerator ReturnAfterDelay(GameObject go, float delay)
    {
        yield return new WaitForSeconds(delay);
        ReturnToPool(go);
    }

    //#.반납
    public void ReturnToPool(GameObject go)
    {
        go.SetActive(false);
        bullet.Enqueue(go);
    }
}
