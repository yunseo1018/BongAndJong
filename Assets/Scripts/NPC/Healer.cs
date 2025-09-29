using UnityEngine;

public class Healer : MonoBehaviour
{
    public ItemData heal;
    public Vector3 panelPos;
    public Animator soldOut;
    public int healAmount = 30;

    bool isPlayer;
    PlayerHP playerHP;

    void Update()
    {
        if (isPlayer && Input.GetKeyDown(KeyCode.F))
        {
            if(PlayerManager.instance.totalGold >= heal.price)
            {
                Heal();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            NPC.npc.itemNpc.ShowPrompt(heal, transform.position + panelPos, 0);
            isPlayer = true;

            playerHP = collision.GetComponent<PlayerHP>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            NPC.npc.itemNpc.HidePrompt();
            isPlayer = false;
        }
    }

    void Heal()
    {
        soldOut.SetTrigger("SoldOut");
        playerHP.Heal(healAmount);
        //Destroy(gameObject);
    }
}
