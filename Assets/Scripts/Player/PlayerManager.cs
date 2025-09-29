using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;

    [Header("# Scripts")]
    public Player player;
    public PlayerHP playerHP;
    public StackManager stackHP;
    public PlayerInventory playerInventory;
    public Gold gold;
    public ShakeCamera shakeCamera;
    public RuntimeStatsAggregator statsAgency;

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

    [Header("소지한 골드")]
    public int totalGold = 0;

    [HideInInspector] public bool isSpawn = false;
    [HideInInspector] public bool isFinalScene = false;

    void Awake()
    {
        if(instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateGlodUI(0);
    }

    void Update()
    {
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
        if (playerHP != null)
        {
            hpBar.maxValue = playerHP.maxHealth;
            hpBar.value = playerHP.currentHealth;
            hpText.text = $"{playerHP.currentHealth} / {playerHP.maxHealth}";
        }

        if (stackHP != null)
        {
            stackHpBar.maxValue = stackHP.maxStackHP;
            stackHpBar.value = stackHP.currentStackHP;
            stackHpText.text = $"{stackHP.currentStackHP} / {stackHP.maxStackHP}";
        }

        goldText.text = totalGold.ToString();
    }

    //#. 아이템별 가격에 맞게 판매하기
    public void ItemSell(ItemData data)
    {
        int sellPrice = 0;
        sellPrice = 500;
        //switch (data.tier)
        //{
        //    case ItemTier.일반:
        //        sellPrice = 350;
        //        break;
        //    case ItemTier.희귀:
        //        sellPrice = 422;
        //        break;
        //    case ItemTier.전설:
        //        sellPrice = 545;
        //        break;
        //    case ItemTier.고대:
        //        sellPrice = 700;
        //        break;
        //}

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

        isSpawn = true;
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
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(0);
    }

    //#.모든 스탯 업그레이드
    public void AllStatsUpgrade()
    {
        RuntimeStatsAggregator.instance.RecalculateAll();
        playerHP.RecalculateAndApplyMaxHealth(true);
        stackHP.RecalculateAndApplyMaxStack();
        UpdateAllUI();
    }

}
