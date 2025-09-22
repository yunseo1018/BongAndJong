using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopStatUpgrade : MonoBehaviour
{
    [Header("# Scripts")]
    public PlayerStats playerStats;
    public PlayerInventory playerInventory;
    public UpgradeProgression progression;
    public RuntimeStatsAggregator aggregator;

    [Header("# 레벨업 설정")]
    public int maxLevel = 5;
    public int baseHealth = 100;
    public int baseAttack = 10;
    public int baseStack = 100;
    public float baseSpeed = 5f;

    [Header("# 레벨업 증가값")]
    public int healthIncrement = 10;
    public float attackIncrement = 0.05f;  // 5%
    public int stackIncrement = 10;
    public float speedIncrement = 0.02f;

    [Header("# 현재 업그레이드 레벨")]
    [Range(1, 6)] public int healthLevel = 1;
    [Range(1, 6)] public int attackLevel = 1;
    [Range(1, 6)] public int speedLevel = 1;
    [Range(1, 6)] public int stackLevel = 1;

    [Header("소지한 골드")]
    public int totalGold = 0;

    [Header("# UI")]
    public Text[] levelText;
    public Text costText;
    public Text contentsText;
    public RectTransform[] stats;
    public RectTransform select;

    //#. 조이스틱
    public int currentIndex = 0;

    void Start()
    {
        ApplyAllStats();
        UpdateUI();
    }


    void OnEnable()
    {
        totalGold = PlayerManager.instace.totalGold;

        currentIndex = 0;
        MoveSelector();
    }

    private void Update()
    {
        Joystick();
        
        if (Input.GetKeyDown(KeyCode.Return))
        {
            switch(currentIndex)
            {
                case 0:
                    UpgradeHealth();
                    break;
                case 1:
                    UpgradeAttack();
                    break;
                case 2:
                    UpgradeStack();
                    break;
                case 3:
                    UpgradeSpeed();
                    break;

            }
        }
    }

    // 인벤토리 조이스틱
    void Joystick()
    {
        // 방향키 이동
        int prevIndex = currentIndex;

        // 방향키 이동 시 "행 경계"를 고려하여 이동 제한
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if(currentIndex > 0)
                currentIndex--;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (currentIndex < stats.Length -1) // 오른쪽 끝 아님
                currentIndex++;
        }

        if (prevIndex != currentIndex)
        {
            SoundManager.instance.SoundPlayer(SoundType.SlotMove);
            MoveSelector();
            UpdateUI();
        }
    }

    //# UI
    public void UpdateUI()
    {
        levelText[0].text = healthLevel.ToString();
        levelText[1].text = attackLevel.ToString();
        levelText[2].text = stackLevel.ToString();
        levelText[3].text = speedLevel.ToString();

        if (currentIndex == 0)
        {
            costText.text = healthLevel >= 6 ? "만렙" : "가격: $" + progression.healthCostPerLevel[healthLevel-1].ToString();
            contentsText.text = healthLevel >= 6 ? "" : progression.healthContents[healthLevel -1];
        }
        else if(currentIndex == 1)
        {
            costText.text = attackLevel >= 6 ? "만렙" : "가격: $" + progression.attackCostPerLevel[attackLevel - 1].ToString();
            contentsText.text = attackLevel >= 6 ? "" : progression.attackContents[attackLevel - 1];
        }
        else if (currentIndex == 2)
        {
            costText.text = stackLevel >= 6 ? "만렙" : "가격: $" + progression.stackCostPerLevel[stackLevel - 1].ToString();
            contentsText.text = stackLevel >= 6 ? "" : progression.stackContents[stackLevel - 1];
        }
        else if (currentIndex == 3)
        {
            costText.text = speedLevel >= 6 ? "만렙" : "가격: $" + progression.speedCostPerLevel[speedLevel - 1].ToString();
            contentsText.text = speedLevel >= 6 ? "" : progression.speedContents[speedLevel - 1];
        }

    }

    //#. 선택 버튼
    void MoveSelector()
    {
        select.position = stats[currentIndex].position;
    }

    // 공통 함수 초기화
    public void ApplyAllStats()
    {
        //var inv = playerInventory.items;

        //// 상점 업그레이드 기반 스탯 계산
        //playerStats.health = baseHealth + healthIncrement * (healthLevel - 1);
        //playerStats.stackLimit = baseStack + stackIncrement * (stackLevel - 1);
        //playerStats.attackPower = Mathf.RoundToInt(baseAttack * Mathf.Pow(1f + attackIncrement, attackLevel - 1));
        //playerStats.moveSpeed = baseSpeed * Mathf.Pow(1f + speedIncrement, speedLevel - 1);

        //// 아이템 기반 합산
        //playerStats.ApplyItemStats(inv);
        aggregator?.RecalculateAll();
        UpdateUI();
    }

    // 체력 증가
    public void UpgradeHealth()
    {
        if (healthLevel > maxLevel) return;

        int cost = progression.healthCostPerLevel[healthLevel - 1];

        if (totalGold < cost)
        {
            Debug.Log("돈이 모자름..");
            return;
        }

        SoundManager.instance.SoundPlayer(SoundType.Gold);
        PlayerManager.instace.totalGold -= cost;
        healthLevel++;

        ApplyAllStats();
        UpdateUI();
    }

    // 공격력 증가
    public void UpgradeAttack()
    {
        if (attackLevel > maxLevel) return;

        int cost = progression.attackCostPerLevel[attackLevel - 1];

        if (totalGold < cost)
        {
            Debug.Log("돈이 모자름..");
            return;
        }

        SoundManager.instance.SoundPlayer(SoundType.Gold);
        PlayerManager.instace.totalGold -= cost;
        attackLevel++;

        ApplyAllStats();
        UpdateUI();
    }

    // 스택량 증가
    public void UpgradeStack()
    {
        if (stackLevel > maxLevel) return;

        int cost = progression.stackCostPerLevel[stackLevel - 1];

        if (totalGold < cost)
        {
            Debug.Log("돈이 모자름..");
            return;
        }

        SoundManager.instance.SoundPlayer(SoundType.Gold);
        PlayerManager.instace.totalGold -= cost;
        stackLevel++;

        ApplyAllStats();
        UpdateUI();
    }

    // 스피드 증가
    public void UpgradeSpeed()
    {
        if (speedLevel > maxLevel) return;

        int cost = progression.speedCostPerLevel[speedLevel - 1];

        if (totalGold < cost)
        {
            Debug.Log("돈이 모자름..");
            return;
        }

        SoundManager.instance.SoundPlayer(SoundType.Gold);
        PlayerManager.instace.totalGold -= cost;
        speedLevel++;

        ApplyAllStats();
        UpdateUI();
    }
}
