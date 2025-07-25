using System.Collections;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;

public class Item : MonoBehaviour
{
    public ItemData itemData;
    public bool isPlayerInRange = false;
    public int itemID; //#. 0: Drop 1: Box
    private bool positionFixed = false; // 한 번 정해지면 고정

    void Start()
    {
        // 드랍된 아이템의 아이콘 적용
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = itemData.icon;
    }

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.F))
        {
            CaseItem();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;

            if (!positionFixed)
            {
                Vector3 offset = Vector3.zero;

                // 플레이어와 내 위치 비교 → 왼쪽/오른쪽 배치 결정
                if (collision.transform.position.x < transform.position.x)
                    offset = new Vector3(2.5f, 3f, 0); // 플레이어 왼쪽 → 패널 오른쪽
                else
                    offset = new Vector3(-2.5f, 3f, 0); // 플레이어 오른쪽 → 패널 왼쪽

                Vector3 panelPos = transform.position + offset;

                ItemNPC.npcItem.ShowPrompt(itemData, panelPos, itemID);
                positionFixed = true; // 고정!
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            positionFixed = false; // 다음 진입 시 재판단 가능하게

            // NPC
            ItemNPC.npcItem.HidePrompt();
        }
    }

    public void CaseItem()
    {
        switch (itemID)
        {
            case 0: //#. DropItem
                if (PlayerUIManager.instace.totalGold >= itemData.price)
                {
                    PlayerUIManager.instace.totalGold -= itemData.price;
                    PlayerInventory.instance.AddItem(itemData);

                    Debug.Log($"{itemData.itemName} 구매 완료!");
                    Destroy(gameObject); // 아이템 제거
                }
                else
                {
                    Debug.Log("돈이 모자름..");
                }
                break;
            case 1: //#. BoxItem
                PlayerInventory.instance.AddItem(itemData);
                Debug.Log($"{itemData.itemName} 구매 완료!");
                GameObject[] items = GameObject.FindGameObjectsWithTag("BoxItem");
                foreach (GameObject item in items) 
                    Destroy(item); // 보기 3개중 선택하면 아이템 제거
                break;
        }
    }
}
