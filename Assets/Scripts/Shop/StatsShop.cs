using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsShop : MonoBehaviour
{
    public GameObject statsPanel;
    public Vector3 npcPos;

    bool isOnOff = false;
    bool isTirgger = false;
    public float waitEsc = 0.1f;

    void Update()
    {
        if (isTirgger && Input.GetKeyDown(KeyCode.F))
        {
            isOnOff = !isOnOff;
            InventoryUI.instance.isInventory = isOnOff;
            InventoryUI.instance.isShop = isOnOff;
            statsPanel.SetActive(isOnOff);
            SoundManager.instance.SoundPlayer(SoundType.SlotMove);
            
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
            StartCoroutine(WaitEsc(isOnOff));
            statsPanel.SetActive(isOnOff);
            Time.timeScale = 1f;
            SoundManager.instance.SoundPlayer(SoundType.SlotMove);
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

    IEnumerator WaitEsc(bool isOnOff)
    {
        yield return new WaitForSeconds(waitEsc);
        InventoryUI.instance.isInventory = isOnOff;
        InventoryUI.instance.isShop = isOnOff;
    }
}
