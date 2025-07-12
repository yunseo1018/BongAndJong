using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory instance;

    public List<ItemData> items = new List<ItemData>();
    public int maxSlots = 9;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // #. 아이템 먹기
    public bool AddItem(ItemData newItem)
    {
        if(items.Count >= maxSlots) return false;
       
        items.Add(newItem); 

        // 아이템 스탯 적용
        PlayerUIManager.instace.playerStats.ApplyItemStats(items);
        InventoryUI.instance.UpdateInventoryDisplay(items);
        return true;
    }
}
