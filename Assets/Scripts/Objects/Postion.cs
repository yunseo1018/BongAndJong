using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Postion : MonoBehaviour
{
    [Header("# 포션 설정")]
    public int healMinValue = 8;
    public int healMaxValue = 15;

    Collider2D[] colls;
    
    private void Awake()
    {
        colls = GetComponentsInChildren<Collider2D>();    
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
        if (collision.CompareTag("Player"))
        {
            //#. 랜덤 함수
            int healAmount = Random.Range(healMinValue, healMaxValue);

            PlayerManager.instace.playerHP.Heal(healAmount);
            PlayerManager.instace.objectPooler.PostionReturnToPool(gameObject);
        }
    }
}
