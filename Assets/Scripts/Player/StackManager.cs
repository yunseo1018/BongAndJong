using UnityEngine;

public class StackManager : MonoBehaviour
{
    [Header("스택 게이지")]
    public int baseMaxStack = 100;   // ★ 베이스 스택
    public int maxStackHP = 100;  // (= base + add)
    public int currentStackHP = 0;

    void Start()
    {
        // 최초 집계 및 반영
        RuntimeStatsAggregator.instance.RecalculateAll();
        RecalculateAndApplyMaxStack();

        PlayerManager.instance.UpdateStackHpUI();
    }

    /// 집계기의 가산(stats.add.stack)을 더해 MaxStack을 ‘절대 세팅’
    public void RecalculateAndApplyMaxStack()
    {
        int addStack = RuntimeStatsAggregator.instance.stats.add.stack;
        int final = Mathf.Max(0, baseMaxStack + addStack);

        maxStackHP = final;

        // Max 변경분만큼 current도 보정(상승/감소 모두)
        currentStackHP = Mathf.Clamp(currentStackHP , 0, maxStackHP);
        PlayerManager.instance.UpdateStackHpUI();
    }

    public void Attack()
    {
        currentStackHP = Mathf.Clamp(currentStackHP + 20, 0, maxStackHP);
        PlayerManager.instance.UpdateStackHpUI();
    }

    public void Parrying()
    {
        currentStackHP = Mathf.Clamp(currentStackHP + 20, 0, maxStackHP);
        PlayerManager.instance.UpdateStackHpUI();
    }

    public void Kill()
    {
        currentStackHP = Mathf.Clamp(currentStackHP + 10, 0, maxStackHP);
        PlayerManager.instance.UpdateStackHpUI();
    }

    public void Boom()
    {
        currentStackHP = Mathf.Clamp(currentStackHP - 25, 0, maxStackHP);
        PlayerManager.instance.UpdateStackHpUI();
    }

    // 필요 시 직접 호출용(권장: 절대세팅 사용)
    public void IncreaseMaxStack(int amount)
    {
        maxStackHP += amount;
        currentStackHP = Mathf.Clamp(currentStackHP + amount, 0, maxStackHP);
        PlayerManager.instance.UpdateStackHpUI();
    }
}
