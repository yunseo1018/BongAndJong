using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParryingSkill : MonoBehaviour
{
    public Collider2D coll;
    public LayerMask targetLayer;
    public float Range;
    RaycastHit2D[] raycast;


    private void Awake()
    {
        coll = GetComponentsInChildren<Collider2D>()[1];
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyAttack"))
        {
            Debug.Log("¼º°ø");
            coll.enabled = true;
        }
    }

    void ParryingSuccess()
    {
       
        raycast = Physics2D.CircleCastAll(transform.position, Range, Vector2.zero, targetLayer);
    }
}
