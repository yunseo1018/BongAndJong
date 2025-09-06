using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instace;

    [Header("# Scripts")]
    public PlayerStats playerStats;
    public UpgradeProgression progression;
    public Player player;
    public PlayerHP playerHP;
    public StackManager stackHP;
    public PlayerInventory playerInventory;
    public Gold gold;

    [Header("# Pool")]
    public ObjectPooler objectPooler;
    public BulletPooler bulletPooler;
    public DamagePopupPooler dmgPopupPooler;

    [Header("# Player UI")]
    public Slider hpBar;
    public Slider stackHpBar;
    public Text hpText;
    public Text stackHpText;
    public Text goldText;

    [Header("# PlayerSpawnEffect")]
    public ParticleSystem spawnEffct;

    [Header("# 플레이어 킬 수")]
    public int killCount = 0;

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
        UpdateAllUI();
    }

    // 공통 함수 초기화
    public void ApplyAllStats()
    {
        var inv = playerInventory.items;

        // 상점 업그레이드 기반 스탯 계산
        playerStats.baseHealth = baseHealth + healthIncrement * (healthLevel - 1);
        playerStats.baseStackLimit = baseStack +  stackIncrement * (stackLevel - 1);
        playerStats.baseAttackPower = Mathf.RoundToInt(baseAttack * Mathf.Pow(1f + attackIncrement, attackLevel - 1));
        playerStats.baseMoveSpeed = baseSpeed * Mathf.Pow(1f + speedIncrement, speedLevel - 1);

        // 아이템 기반 합산
        playerStats.ApplyItemStats(inv);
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

        ApplyAllStats();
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

        ApplyAllStats();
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

        ApplyAllStats();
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

        ApplyAllStats();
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

    //#. 아이템별 가격에 맞게 판매하기
    public void ItemSell(ItemData data)
    {
        int sellPrice = 0;

        switch (data.tier)
        {
            case ItemTier.일반:
                sellPrice = 350;
                break;
            case ItemTier.희귀:
                sellPrice = 422;
                break;
            case ItemTier.전설:
                sellPrice = 545;
                break;
            case ItemTier.고대:
                sellPrice = 700;
                break;
        }

        UpdateGlodUI(sellPrice);
    }

    //#.죽었을때
    public void Replay()
    {
        StartCoroutine(PlayerDie());
    }

    //#. 스테이지 문에서 나갈때
    public void PlayerStart()
    {
        player.gameObject.SetActive(true);
        InventoryUI.instance.isInventory = false;
        InventoryUI.instance.isScene = false;
        player.GetComponent<Rigidbody2D>().gravityScale = 1f;

        //#. 떨어지는 모션
        player.GetComponent<Animator>().SetTrigger("isDroping");
        player.GetComponent<Animator>().SetBool("isLanding", false);
    }

    //#. 스테이지 문 들어갈때
    public void PlayerStop()
    {
        InventoryUI.instance.isInventory = true;
        InventoryUI.instance.isScene = true;

        Vector3 scale = player.transform.localScale;
        scale.x = 1f;
        player.transform.localScale = scale;
        player.GetComponent<Rigidbody2D>().gravityScale = 0f;
        player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        player.gameObject.SetActive(false);
    }

    //#. 플레이어 스폰 이펙트
    public void PlayerSpawn()
    {
        spawnEffct.gameObject.transform.position = player.gameObject.transform.position;
        spawnEffct.Play();
        Invoke(nameof(PlayerStart), 0.75f);
    }

    //#. 플레이어 죽었을때 유예시간
    IEnumerator PlayerDie()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(0);
    }

}
