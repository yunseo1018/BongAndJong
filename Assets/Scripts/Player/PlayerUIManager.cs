using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerUIManager : MonoBehaviour
{
    public static PlayerUIManager instace = null;

    [Header("Scripts")]
    public PlayerStats playerStats;
    public UpgradeProgression progression;
    public PlayerHP playerHP;
    public StackManager StackHP;
    public Gold gold;

    [Header("UI")]
    public Slider hpBar;
    public Slider stackHpBar;
    public Text hpText;
    public Text stackHpText;
    public Text goldText;

    [Header("HP_Tast")]
    public bool damge = false;
    public bool heal = false;
    public bool IncreaseMaxHealth = false;
    public bool DecreaseMaxHealth = false;
    public int amount = 10;

    [Header("레벨업 설정")]
    public int maxLevel = 5;
    public float attackGrowthRate = 0.2f;    // 레벨당 20% 증가

    [Header("현재 업그레이드 레벨")]
    public int healthLevel = 0;
    public int attackLevel = 0;
    public int speedLevel = 0;
    public int stackLevel = 0;

    [Header("소지한 골드")]
    int totalGold = 0;

    void Awake()
    {
        if(instace == null)
        {
            instace = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateGlodUI(totalGold);
    }

    void Update()
    {
        Tast();
    }

    //#. PlayerHP 업데이트
    public void UpdatePlayerHpUI()
    {
        if (hpBar != null)
        {
            hpBar.maxValue = playerHP.maxHealth;
            hpBar.value = playerHP.currentHealth;
        }

        if (hpText != null)
        {
            hpText.text = $"{playerHP.currentHealth} / {playerHP.maxHealth}";
        }
    }
    
    //#. ParingHP 업데이트
    public void UpdateStackHpUI()
    {
        if (hpBar != null)
        {
            stackHpBar.maxValue = StackHP.maxStackHP;
            stackHpBar.value = StackHP.currentStackHP;
        }

        if (hpText != null)
        {
            stackHpText.text = $"{StackHP.currentStackHP} / {StackHP.maxStackHP}";
        }
    }

    //#. 골드UI 업데이트
    public void UpdateGlodUI(int goldValue)
    {
        totalGold += goldValue;
        goldText.text = totalGold.ToString() ;
    }

    
    public void Replay()
    {
        SceneManager.LoadScene(0);
    }

    public void Tast()
    {
        if (damge)
        {
            playerHP.TakeDamge(amount);
        }
        if (heal)
        {
            playerHP.Heal(amount);
        }
        if (IncreaseMaxHealth)
        {
            playerHP.IncreaseMaxHealth(amount);
        }
        if (DecreaseMaxHealth)
        {
            playerHP.DecreaseMaxHealth(amount);
        }
        damge = false;
        heal = false;
        IncreaseMaxHealth = false;
        DecreaseMaxHealth = false;
    }
}
