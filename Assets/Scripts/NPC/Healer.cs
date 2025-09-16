using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class Healer : MonoBehaviour
{
    public ItemData heal;
    public Vector3 panelPos;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            NPC.npc.itemNpc.ShowPrompt(heal, panelPos, 0);
        }
    }
}
