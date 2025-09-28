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
        // 최초 집계 및 적용
        RecalculateAndApplyMaxHealth();   // max = base + add.health
        currentHealth = maxHealth;
        PlayerManager.instance.UpdatePlayerHpUI();
        RuntimeStatsAggregator.instance.RecalculateAll();
    }

    /// <summary>
    /// 집계기의 가산분(stats.add.health)을 베이스에 더해 MaxHP를 ‘절대 세팅’으로 갱신
    /// </summary>
    public void RecalculateAndApplyMaxHealth(bool keepCurrentRatio = false)
    {
        int addHP = RuntimeStatsAggregator.instance.stats.add.health;
        int newMax = Mathf.Max(1, baseMaxHealth + addHP);

        if (keepCurrentRatio && maxHealth > 0)
        {
            float ratio = (float)currentHealth / maxHealth;
            maxHealth = newMax;
            currentHealth = Mathf.Clamp(Mathf.RoundToInt(newMax * ratio), 0, maxHealth);
        }
        else
        {
            int delta = newMax - maxHealth;
            maxHealth = newMax;
            currentHealth = Mathf.Clamp(currentHealth + delta, 0, maxHealth);
        }

        PlayerManager.instance.UpdatePlayerHpUI();
    }

    /// <summary>
    /// 외부에서 업그레이드/아이템 변경 직후 호출하면 즉시 반영됨
    /// </summary>
    public void ApplyRuntimeUpgrades(bool keepCurrentRatio = false)
    {
        RuntimeStatsAggregator.instance.RecalculateAll();
        RecalculateAndApplyMaxHealth(keepCurrentRatio);
    }

    public void TakeDamge(int damage)
    {
        if (isDead || (parryingLogic != null && parryingLogic.isParryingSuccess)) return;

        // 방어력(가산) : 아이템 직접 합 + 집계기 가산 둘 다 포함 가능
        float additiveDefense = 0f;

        // 기존 아이템 루프 유지 (원하면 제거하고 aggr만 써도 됨)
        var inv = PlayerManager.instance.playerInventory;
        if (inv?.items != null)
        {
            for (int i = 0; i < inv.items.Count; i++)
            {
                var it = inv.items[i];
                if (it?.stat != null) additiveDefense += it.stat.defense;
            }
        }

        additiveDefense += RuntimeStatsAggregator.instance.stats.add.defense;

        float defense = Mathf.Clamp01(additiveDefense);   // 0~1
        int final = Mathf.RoundToInt(damage * (1f - defense));

        currentHealth = Mathf.Clamp(currentHealth - final, 0, maxHealth);
        PlayerManager.instance.UpdatePlayerHpUI();
        ShowDamageText_OnPlayer(final, Color.red);

        if (currentHealth <= 0) Die();
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0) return;

        int before = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        int effective = currentHealth - before;
        PlayerManager.instance.UpdatePlayerHpUI();

        if (effective <= 0) return;
        if (healEffct) healEffct.Play();
        ShowDamageText_OnPlayer(effective, Color.green);
    }

    // 아래 둘은 특수 상황(직접 증감해야 할 때)만 사용 권장
    public void IncreaseMaxHealth(int amount)
    {
        if (isDead) return;
        maxHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        PlayerManager.instance.UpdatePlayerHpUI();
    }

    public void DecreaseMaxHealth(int amount)
    {
        if (isDead) return;
        maxHealth = Mathf.Max(1, maxHealth - amount);
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        PlayerManager.instance.UpdatePlayerHpUI();
    }

    void Die()
    {
        isDead = true;
        Time.timeScale = 0f;
        PlayerManager.instance.shakeCamera.OnShakeCamera(0.25f, 8f);
        PlayerManager.instance.Replay();
    }

    void ShowDamageText_OnPlayer(int damage, Color color)
    {
        GameObject popup = damgePool.GetPopup();
        Vector3 spawnPos = transform.position + new Vector3(0, 1.5f, 0);
        DamgePopup popupScript = popup.GetComponent<DamgePopup>();
        popupScript.Setup(damage, spawnPos, damgePool, color);
    }
}