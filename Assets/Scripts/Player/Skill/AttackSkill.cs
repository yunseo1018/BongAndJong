using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackSkill : MonoBehaviour
{
    [Header("# 스탯")]
    [SerializeField] private float damage;
    public PlayerStats playerStats;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //#. 에너미 데미지 적용
        switch(collision.tag)
        {
            case "MeleeEnemy":
                MeleeEnemyHP meleeHP = collision.GetComponent<MeleeEnemyHP>();
                meleeHP.TakeDamge((int)damage);
                break;
            case "RangeEnemy":
                RangeEnemyHP RangeHP = collision.GetComponent<RangeEnemyHP>();
                RangeHP.TakeDamge((int)damage);
                break;
            case "BigEnemy":
                BigEnemyHP bigEnemyHP = collision.GetComponent<BigEnemyHP>();
                bigEnemyHP.TakeDamge((int)damage);
                break;
        }
    }
}
