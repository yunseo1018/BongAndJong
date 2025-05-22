using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    public DamgePoupPool damgePool;

    [Header("Player Health")]
    public int baseMaxHealth = 100; //Basic HP
    public int currentHealth;
    public int maxHealth; // 유동적 HP
    
    [HideInInspector] public bool isDead = false;

    void Start()
    {
        maxHealth = baseMaxHealth;
        currentHealth = maxHealth;
        PlayerUIManager.instace.UpdatePlayerHpUI();
    }

    //#. 데미지 처리
    public void TakeDamge(int damge)
    {
        if(isDead) return;

        currentHealth -= damge;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        PlayerUIManager.instace.UpdatePlayerHpUI();
        ShowDamageText_OnPlayer(damge);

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
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        PlayerUIManager.instace.UpdatePlayerHpUI();
    }

    //#. 최대 체력 증가
    public void IncreaseMaxHealth(int amount)
    {
        if (isDead) return;

        maxHealth += amount;
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        PlayerUIManager.instace.UpdatePlayerHpUI();
    }

    //#. 최대 체력 감소
    public void DecreaseMaxHealth(int amount)
    {
        if (isDead) return;

        maxHealth -= amount;
        maxHealth = Mathf.Max(100, maxHealth);
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        PlayerUIManager.instace.UpdatePlayerHpUI();
    }
    
    //#. 사망
    void Die()
    {
        isDead = true;
        Debug.Log("플레이어 사망");
    }

    //#.플레이어 데미지 팝업
    void ShowDamageText_OnPlayer(int damge)
    {
        GameObject popup = damgePool.GetPopup();
        Vector3 spawnPos = transform.position + new Vector3(0, 1.5f, 0);
        DamgePopup popupScript = popup.GetComponent<DamgePopup>();
        popupScript.Setup(damge, spawnPos, damgePool, Color.red);
    }
}
