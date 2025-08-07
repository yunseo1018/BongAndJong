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
    private string[] tags = new string[2] { "ShopItem", "BoxItem" };
    public bool isReplacing = false;

    // #. 아이템 먹기
    public bool AddItem(ItemData newItem)
    {
        // 슬롯 꽉 찼을때 인벤토리 창 활성화
        if (items.Count >= maxSlots)
        {
            pendingItem = newItem;
            isReplacing = true;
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

        //적용 및 UI
        PlayerManager.instace.playerStats.ApplyItemStats(items);
        InventoryUI.instance.UpdateInventoryDisplay(items);

        ClearReplaceState();
    }

    // 상점 아이템 임시 저장
    public void GetShopItem(Item item)
    {
        shopItem = item;
        Debug.Log("아이템 저장");
    }

    // 상점 아이템 먹음
    public void ItemSelectDestroy()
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

    // 박스 보상 아이템 임시 저장
    public void GetBoxItem(Item item)
    {
        boxItem.Add(item);
    }
    
    // 박스 아이템 먹음
    //public void BoxItemDestroy()
    //{
    //    switch (shopItem.tag)
    //    {
    //        case "ShopItem":
    //            Destroy(shopItem.gameObject);
    //            break;
    //        case "BoxItem":
    //            foreach (Item item in boxItem)
    //            {
    //                Destroy(item.gameObject);
    //            }
    //            break;
    //    }
    //}

    public void CancelReplace()
    {
        ClearReplaceState();
    }

    // 초기화
    public void ClearReplaceState()
    {
        Debug.Log("초기화");
        pendingItem = null;
        shopItem = null;
        boxItem.Clear();
        isReplacing = false;
    }
}
