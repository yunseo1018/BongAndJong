using UnityEngine;

public class StackManager : MonoBehaviour
{
    [Header("스택 게이지")]
    public int maxStackHP = 100;
    public int currentStackHP = 0;

    void Start()
    {
        PlayerManager.instace.UpdateStackHpUI();
    }
    
    public void Attack()
    {
        currentStackHP += 20;
        currentStackHP = Mathf.Clamp(currentStackHP, 0, maxStackHP);
        PlayerManager.instace.UpdateStackHpUI();
    }

    public void Paring()
    {
        currentStackHP += 20;
        currentStackHP = Mathf.Clamp(currentStackHP, 0, maxStackHP);
        PlayerManager.instace.UpdateStackHpUI();
    }

    public void Kill()
    {
        currentStackHP += 10;
        currentStackHP = Mathf.Clamp(currentStackHP, 0, maxStackHP);
        PlayerManager.instace.UpdateStackHpUI();
    }

    public void Boom()
    {
        currentStackHP -= 25;
        currentStackHP = Mathf.Clamp(currentStackHP, 0, maxStackHP);
        PlayerManager.instace.UpdateStackHpUI();
    }

    //#. 최대 스택 증가
    public void IncreaseMaxStack(int amount)
    {
        maxStackHP += amount;
        currentStackHP += amount;
        currentStackHP = Mathf.Clamp(currentStackHP, 0, maxStackHP);
        PlayerManager.instace.UpdatePlayerHpUI();
    }

}
