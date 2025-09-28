using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Postion : MonoBehaviour
{
    [Header("# 포션 설정")]
    public int healMinValue = 8;
    public int healMaxValue = 15;

    Collider2D[] colls;
    Rigidbody2D rigid;
    
    private void Awake()
    {
        colls = GetComponentsInChildren<Collider2D>();   
        rigid = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        foreach (Collider2D coll in colls)
        {
            coll.enabled = true;
        }
    }

    void OnDisable()
    {
        foreach (Collider2D coll in colls)
        {
            coll.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground") || collision.CompareTag("Floor"))
            rigid.velocity =  new Vector2(0, rigid.velocity.y);

        if (collision.CompareTag("Player"))
        {
            //#. 랜덤 함수
            int healAmount = Random.Range(healMinValue, healMaxValue);

            PlayerManager.instance.playerHP.Heal(healAmount);
            PlayerManager.instance.objectPooler.PostionReturnToPool(gameObject);
        }
    }

    public void GetPostion()
    {
        if (gameObject.activeSelf)
        {
            PlayerManager.instance.objectPooler.PostionReturnToPool(gameObject);
        }
    }
}
