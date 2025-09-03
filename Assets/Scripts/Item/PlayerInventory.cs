using System.Collections;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<ItemData> items = new List<ItemData>();
    public int maxSlots = 9;

    private ItemData pendingItem = null;
    [HideInInspector] public Item shopItem = null;
    [HideInInspector] public List<Item> boxItem = new List<Item>();
    public bool isReplacing = false;
    
    private string[] tags = new string[2] { "ShopItem", "BoxItem" };
    private int boxID;

    // #. 아이템 먹기
    public bool AddItem(ItemData newItem, int itemID)
    {
        // 슬롯 꽉 찼을때 인벤토리 창 활성화
        if (items.Count >= maxSlots)
        {
            pendingItem = newItem;
            isReplacing = true;
            boxID = itemID;
            InventoryUI.instance.ShowInventoryReplaceMode(newItem, items);
            return false;
        }

        items.Add(newItem);

        // 아이템 스탯 적용
        PlayerManager.instace.playerStats.ApplyItemStats(items);
        InventoryUI.instance.UpdateInventoryDisplay(items);
        return true;
    }

    // 아이템 교체(교체할 아이템 슬롯 인덱스 전달)
    public void ConfirmReplace(int indexToReplace)
    {
        if (!isReplacing || pendingItem == null) return;

        // #. 아래 주석들 나중에 인벤토리 9개 꽉찼을때 아이템 교체할때 사용하기
        // 드랍 위치: 플레이어 앞
        Vector3 dropPos = InventoryUI.instance.playerTransform.position + new Vector3(0f, 0.3f, 0f);

        // 프리팹 생성 후 정보 전달
        GameObject drop = Instantiate(InventoryUI.instance.droppedItemPrefab, dropPos, Quaternion.identity);
        drop.GetComponent<Item>().itemData = items[indexToReplace];
        drop.tag = tags[0]; //#. ShopItem

        //교체
        items[indexToReplace] = pendingItem;

        //#. 결제: Shop에서 판매할때만 가격 차감, 스테이지 보상 아이템은 차감 XXXXX 
        PlayerManager.instace.totalGold -= boxID == 0 ? pendingItem.price : 0;
        
        //적용 및 UI
        PlayerManager.instace.playerStats.ApplyItemStats(items);
        InventoryUI.instance.UpdateInventoryDisplay(items);

        ClearReplaceState();
    }

    // 상점 아이템 임시 저장
    public void GetShopItem(Item item)
    {
        shopItem = item;
    }

    // 박스 보상 아이템 임시 저장
    public void GetBoxItem(Item item)
    {
        boxItem.Add(item);
    }

    // 아이템별 제거 개수 
    public void ItemSelectDestroy()
    {
        if (shopItem != null)
        {
            if (shopItem.tag == tags[0]) //#. ShopItem
            {
                Destroy(shopItem.gameObject);
            }
            else if (shopItem.tag == tags[1]) //#. BoxItem
            {
                foreach (Item item in boxItem)
                {
                    Destroy(item.gameObject);
                }
            }
        }
        else
        {
                Debug.Log("SoloItem 없음");
        }
    }

    public void CancelReplace()
    {
        ClearReplaceState();
    }

    // 초기화
    public void ClearReplaceState()
    {
        pendingItem = null;
        shopItem = null;
        boxItem.Clear();
        isReplacing = false;
    }
}
