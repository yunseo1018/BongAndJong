using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeProgression", menuName = "Stats/Upgrade Progression")]
public class UpgradeProgression : ScriptableObject
{
    [Header("Health Upgrade")]
   // public int[] healthGainPerLevel;   // 각 레벨마다의 스탯
    public int[] healthCostPerLevel;   // 레벨 올리는 비용
    public string[] healthContents;

    [Header("Attack Upgrade")]
    //public int[] attackGainPerLevel;
    public int[] attackCostPerLevel;
    public string[] attackContents;

    [Header("Stack Upgrade")]
    //public int[] stackGainPerLevel;
    public int[] stackCostPerLevel;
    public string[] stackContents;

    [Header("Speed Upgrade")]
    //public float[] speedGainPerLevel;
    public int[] speedCostPerLevel;
    public string[] speedContents;
}
