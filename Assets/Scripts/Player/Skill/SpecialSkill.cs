using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialSkill : MonoBehaviour
{
    [Header("# 스탯")]
    [SerializeField] private float damage;
    public PlayerStats playerStats;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //#. 에너미 데미지 적용
    }
}
