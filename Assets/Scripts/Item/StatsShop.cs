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
            statsPanel.SetActive(isOnOff);

            if (isOnOff) Time.timeScale = 0f;
            else Time.timeScale = 1f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        isTirgger = true;

        NPC.npc.ShowPrompt("Ω∫≈»∫∏±‚", transform.position + npcPos);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        isTirgger = false;

        NPC.npc.HidePrompt();
    }
}
