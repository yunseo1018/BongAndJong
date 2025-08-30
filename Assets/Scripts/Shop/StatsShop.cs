using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsShop : MonoBehaviour
{
    public GameObject statsPanel;
    public Vector3 npcPos;

    bool isOnOff = false;
    bool isTirgger = false;

    void Update()
    {
        if (isTirgger && Input.GetKeyDown(KeyCode.F))
        {
            isOnOff = !isOnOff;
            InventoryUI.instance.inInventory = isOnOff;
            InventoryUI.instance.isShop = isOnOff;
            statsPanel.SetActive(isOnOff);

            
            if (isOnOff)
            {
                Time.timeScale = 0f;
            }
            else 
            {
                Time.timeScale = 1f;
            }
        }

        //#. ½ºÅÈ Ã¢ ³ª°¡±â
        if (isOnOff && Input.GetKeyDown(KeyCode.Escape))
        {
            isOnOff = false;
            InventoryUI.instance.inInventory = isOnOff;
            InventoryUI.instance.isShop = isOnOff;
            statsPanel.SetActive(isOnOff);
            Time.timeScale = 1f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isTirgger = true;
            NPC.npc.ShowPrompt("½ºÅÈº¸±â", transform.position + npcPos, Vector2.zero);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isTirgger = false;
            NPC.npc.HidePrompt();
        }
    }
}
