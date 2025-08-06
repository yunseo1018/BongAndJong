using System.Collections;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<ItemData> items = new List<ItemData>();
    public int maxSlots = 9;

    private ItemData pendingItem = null;
    public bool isReplacing = false;

    // #. 아이템 먹기
    public bool AddItem(ItemData newItem)
    {
        // 슬롯 꽉 찼을때
        if (items.Count >= maxSlots)
        {
            pendingItem = newItem;
            isReplacing = true;
            InventoryUI.instance.ShowInventoryReplaceMode(newItem);
            return false;
        }

        items.Add(newItem);

        // 아이템 스탯 적용
        PlayerManager.instace.playerStats.ApplyItemStats(items);
        InventoryUI.instance.UpdateInventoryDisplay(items);
        return true;
    }

    // 아이템 교체
    public void ConfirmReplace(int indexToReplace)
    {
        if (!isReplacing || pendingItem == null) return;

        // #. 아래 주석들 나중에 인벤토리 9개 꽉찼을때 아이템 교체할때 사용하기
        // 드랍 위치: 플레이어 앞
        Vector3 dropPos = InventoryUI.instance.playerTransform.position + new Vector3(0f, 0.3f, 0f);

        // 프리팹 생성 후 정보 전달
        GameObject drop = Instantiate(InventoryUI.instance.droppedItemPrefab, dropPos, Quaternion.identity);
        drop.GetComponent<Item>().itemData = items[indexToReplace];

        //교체
        items[indexToReplace] = pendingItem;

        //적용 및 UI
        PlayerManager.instace.playerStats.ApplyItemStats(items);
        InventoryUI.instance.UpdateInventoryDisplay(items);

        ClearReplaceState();
    }

    public void CancelReplace()
    {
        ClearReplaceState();
        InventoryUI.instance.HideInventoryPanel();
    }

    public void ClearReplaceState()
    {
        pendingItem = null;
        isReplacing = false;
    }
}
