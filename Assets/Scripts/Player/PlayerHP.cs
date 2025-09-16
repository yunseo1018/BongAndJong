using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    public DamagePopupPooler damgePool;

    public ParryingSkill parryingLogic;

    [Header("# Player Health")]
    public int baseMaxHealth = 100; //Basic HP
    public int currentHealth;
    public int maxHealth; // 유동적 HP
    
    [HideInInspector] public bool isDead = false;

    [Header("# PlayerHealEffect")]
    public ParticleSystem healEffct;

    void Awake()
    {
        parryingLogic = GetComponentInChildren<ParryingSkill>();
    }

    void Start()
    {
        maxHealth = baseMaxHealth;
        currentHealth = maxHealth;
        PlayerManager.instace.UpdatePlayerHpUI();
    }

    //#. 데미지 처리
    public void TakeDamge(int damge)
    {
        // 죽음, 패링 성공시 데미지 취소
        if(isDead || parryingLogic.isParryingSuccess) return;

        // 방어력 누적 계산
        float defense = 0f;
        foreach (var item in PlayerManager.instace.playerInventory.items)
        {
            if (item.stat != null)
                defense += item.stat.defense;
        }

        // 데미지 계산
        float finalDamage = damge * (1f - defense);
        int intDamage = Mathf.RoundToInt(finalDamage);

        // 데미지 적용
        currentHealth -= intDamage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        PlayerManager.instace.UpdatePlayerHpUI();
        ShowDamageText_OnPlayer(intDamage, Color.red);

        if (currentHealth <= 0 )
        {
            Die();
        }
    }

    //#. 회복 처리
    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth += amount;

        //#. 체력만큼만 회복
        if (currentHealth > 100 )
        {
            amount -= currentHealth % maxHealth;
        }

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        PlayerManager.instace.UpdatePlayerHpUI();

        //#. 풀 체력이였을 때, Return
        if(amount <= 0 ) { return; }

        //#. 데미지 팝업 및 이펙트
        healEffct.Play();
        ShowDamageText_OnPlayer(amount, Color.green);
    }

    //#. 최대 체력 증가
    public void IncreaseMaxHealth(int amount)
    {
        if (isDead) return;

        maxHealth += amount;
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        PlayerManager.instace.UpdatePlayerHpUI();
    }

    //#. 최대 체력 감소
    public void DecreaseMaxHealth(int amount)
    {
        if (isDead) return;

        maxHealth -= amount;
        currentHealth -= amount;
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        PlayerManager.instace.UpdatePlayerHpUI();
    }
    
    //#. 사망
    void Die()
    {
        isDead = true;
        Time.timeScale = 0f;
        PlayerManager.instace.shakeCamera.OnShakeCamera(0.25f, 1f);
        PlayerManager.instace.Replay();
    }

    //#.플레이어 데미지 팝업
    void ShowDamageText_OnPlayer(int damge, Color color)
    {
        GameObject popup = damgePool.GetPopup();
        Vector3 spawnPos = transform.position + new Vector3(0, 1.5f, 0);
        DamgePopup popupScript = popup.GetComponent<DamgePopup>();
        popupScript.Setup(damge, spawnPos, damgePool, color);
    }
}
