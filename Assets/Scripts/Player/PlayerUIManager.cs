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

    //[Header("HP_Tast")]
    //public bool damge = false;
    //public bool heal = false;
    //public bool IncreaseMaxHealth = false;
    //public bool DecreaseMaxHealth = false;
    //public int amount = 10;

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
        // health
        int hp = baseHealth + healthIncrement * (healthLevel - 1);
        playerStats.health = hp;
        playerHP.maxHealth = hp;

        // attack
        float atkF = baseAttack * Mathf.Pow(1f + attackGrowthRate, attackLevel - 1);
        playerStats.attackPower = Mathf.RoundToInt(atkF);

        // stackLimit
        int sl = baseStack + stackIncrement * (stackLevel - 1);
        playerStats.stackLimit = sl;
        stackHP.maxStackHP = sl;

        // moveSpeed
        playerStats.moveSpeed = baseSpeed + speedIncrement * (speedLevel - 1);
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
        int newHp = baseHealth + healthIncrement * (healthLevel - 1);
        int deltaHp = newHp - playerHP.maxHealth; // 증가량만 전달
        playerStats.health = newHp;
        playerHP.IncreaseMaxHealth(deltaHp);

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

        // 지수 증가: 10 * 1.05^(level-1)
        float atkF = baseAttack * Mathf.Pow(1f + attackGrowthRate, attackLevel - 1);
        playerStats.attackPower = Mathf.RoundToInt(atkF);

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

        int newStack = baseStack + stackIncrement * (stackLevel - 1);
        playerStats.stackLimit = newStack;
        stackHP.maxStackHP = newStack;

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

        float ms = baseSpeed + speedIncrement * (speedLevel - 1);
        playerStats.moveSpeed = ms;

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

    //public void Tast()
    //{
    //    if (damge)
    //    {
    //        playerHP.TakeDamge(amount);
    //    }
    //    if (heal)
    //    {
    //        playerHP.Heal(amount);
    //    }
    //    if (IncreaseMaxHealth)
    //    {
    //        playerHP.IncreaseMaxHealth(amount);
    //    }
    //    if (DecreaseMaxHealth)
    //    {
    //        playerHP.DecreaseMaxHealth(amount);
    //    }
    //    damge = false;
    //    heal = false;
    //    IncreaseMaxHealth = false;
    //    DecreaseMaxHealth = false;
    //}
}
