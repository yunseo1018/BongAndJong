using System.Collections;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;

public class ShopItem : MonoBehaviour
{
    public ItemData itemData;
    public bool isPlayerInRange = false;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;

            NPC.npc.ShowPrompt($"${itemData.price} 구매", transform.position + new Vector3(0f, 1.5f, 0));

            if (isPlayerInRange && Input.GetKey(KeyCode.F))
            {
                if (PlayerUIManager.instace.totalGold >= itemData.price)
                {
                    PlayerUIManager.instace.totalGold -= itemData.price;
                    PlayerInventory.instance.AddItem(itemData);

                    Debug.Log($"{itemData.itemName} 구매 완료!");
                    Destroy(gameObject); // 아이템 제거
                }
                else
                    Debug.Log("돈이 모자름..");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            NPC.npc.HidePrompt();
        }
    }
}
