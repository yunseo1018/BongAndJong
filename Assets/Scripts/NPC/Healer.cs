using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Progress;

public class Healer : MonoBehaviour
{
    public ItemData heal;
    public Vector3 panelPos;
    public Animator soldOut;

    bool isPlayer;
    PlayerHP playerHP;

    void Update()
    {
        if (isPlayer && Input.GetKeyDown(KeyCode.F))
        {
            if(PlayerManager.instace.totalGold >= heal.price)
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
        playerHP.Heal(20);
        //Destroy(gameObject);
    }
}
