using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory instance;

    public List<ItemData> items = new List<ItemData>();
    public int maxSlots = 9;

    public ItemData testItem;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        //AddItem(testItem); // 시작 시 아이템 1개 추가
    }

    public bool AddItem(ItemData newItem)
    {
        if(items.Count >= maxSlots) return false;
       
        items.Add(newItem); ;
        InventoryUI.instance.UpdateInventoryDisplay(items);
        return true;
    }
}
