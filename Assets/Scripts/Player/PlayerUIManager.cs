using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class PlayerUIManager : MonoBehaviour
{
    public static PlayerUIManager instace = null;

    [Header("Scripts")]
    public PlayerStats playerStats;
    public UpgradeProgression progression;
    public PlayerHP playerHP;
    public StackManager stackHP;
    public Gold gold;

    [Header("UI")]
    public Slider hpBar;
    public Slider stackHpBar;
    public Text hpText;
    public Text stackHpText;
    public Text goldText;

    [Header("Panel")]
    public GameObject stats;
    public bool OnOff = false;

    [Header("레벨업 설정")]
    public int maxLevel = 5;
    public int baseHealth = 100;
    public int healthIncrement = 10;
    public int baseAttack = 10;
    public float attackGrowthRate = 0.05f;  // 5%
    public int baseStack = 100;
    public int stackIncrement = 10;
    public float baseSpeed = 5f;
    public float speedIncrement = 0.02f;

    [Header("현재 업그레이드 레벨")]
    [Range(1, 5)] public int healthLevel = 1;
    [Range(1, 5)] public int attackLevel = 1;
    [Range(1, 5)] public int speedLevel = 1;
    [Range(1, 5)] public int stackLevel = 1;


    [Header("소지한 골드")]
    public int totalGold = 0;

    void Awake()
    {
        if(instace == null) instace = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        ApplyAllStats();
        UpdateGlodUI(0);
    }

    void Update()
    {
        StatsPanel();
        UpdateAllUI();
    }

    void StatsPanel()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            stats.SetActive(!OnOff);
            OnOff = !OnOff;
            if (OnOff)
                Time.timeScale = 0f;
            else
                Time.timeScale = 1f;
        }
    }

    // 공통 함수 초기화
    void ApplyAllStats()
    {
        var inv = PlayerInventory.instance.items;

        // 업그레이드 기반 스탯 계산
        playerStats.baseHealth = baseHealth + healthIncrement * (healthLevel - 1);
        playerStats.baseAttackPower = Mathf.RoundToInt(baseAttack * Mathf.Pow(1f + attackGrowthRate, attackLevel - 1));
        playerStats.baseMoveSpeed = baseSpeed + speedIncrement * (speedLevel - 1);
        playerStats.baseStackLimit = baseStack + stackIncrement * (stackLevel - 1);

        // 아이템 기반 합산
        playerStats.ApplyItemStats(inv);

        // UI, 실제 적용
        playerHP.maxHealth = playerStats.totalHealth;
        stackHP.maxStackHP = playerStats.totalStackLimit;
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
        totalGold -= cost;
        healthLevel++;

        // 레벨1→2: +10, 2→3: +10, ...
        //int newHp = baseHealth + healthIncrement * (healthLevel - 1);
        //int deltaHp = newHp - playerHP.maxHealth; // 증가량만 전달
        //playerStats.totalHealth = newHp;
        //playerHP.IncreaseMaxHealth(playerStats.totalHealth);
        ApplyAllStats();
        playerHP.IncreaseMaxHealth(playerStats.totalHealth - playerHP.maxHealth);
        UpdateAllUI();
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
        totalGold -= cost;
        attackLevel++;

        //// 지수 증가: 10 * 1.05^(level-1)
        //float atkF = baseAttack * Mathf.Pow(1f + attackGrowthRate, attackLevel - 1);
        //playerStats.totalAttackPower = Mathf.RoundToInt(atkF);
        ApplyAllStats();
        UpdateAllUI();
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
        totalGold -= cost;
        stackLevel++;

        //int newStack = baseStack + stackIncrement * (stackLevel - 1);
        //playerStats.totalStackLimit = newStack;
        //stackHP.maxStackHP = newStack;
        ApplyAllStats();
        UpdateAllUI();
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
        totalGold -= cost;
        speedLevel++;

        //float ms = baseSpeed + speedIncrement * (speedLevel - 1);
        //playerStats.totalMoveSpeed = ms;
        ApplyAllStats();
        UpdateAllUI();
    }

    //#. PlayerHP 업데이트
    public void UpdatePlayerHpUI()
    {
        hpBar.maxValue = playerHP.maxHealth;
        hpBar.value = playerHP.currentHealth;
        hpText.text = $"{playerHP.currentHealth} / {playerHP.maxHealth}";
    }
    
    //#. ParingHP 업데이트
    public void UpdateStackHpUI()
    {
        stackHpBar.maxValue = stackHP.maxStackHP;
        stackHpBar.value = stackHP.currentStackHP;
        stackHpText.text = $"{stackHP.currentStackHP} / {stackHP.maxStackHP}";
    }

    //#. 골드UI 업데이트
    public void UpdateGlodUI(int goldValue)
    {
        totalGold += goldValue;
        goldText.text = totalGold.ToString() ;
    }

    //#. 전체 UI 업데이트
    public void UpdateAllUI()
    {
        // 체력바
        hpBar.maxValue = playerHP.maxHealth;
        hpBar.value = playerHP.currentHealth;
        hpText.text = $"{playerHP.currentHealth} / {playerHP.maxHealth}";

        // 스텍바
        stackHpBar.maxValue = stackHP.maxStackHP;
        stackHpBar.value = stackHP.currentStackHP;
        stackHpText.text = $"{stackHP.currentStackHP} / {stackHP.maxStackHP}";

        // 골드 텍스트
        goldText.text = totalGold.ToString();
    }

    public void Replay()
    {
        SceneManager.LoadScene(0);
    }

}
