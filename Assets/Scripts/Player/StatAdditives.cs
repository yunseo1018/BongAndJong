using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StatAdditives
{
    // 모두 가산(+)
    public int health;
    public int stack;
    public float defense;
    public float crit;        // 0~1 누적
    public float knockback;

    public void Reset()
    {
        health = 0;
        stack = 0;
        defense = 0f;
        crit = 0.05f;
        knockback = 0f;
    }
}