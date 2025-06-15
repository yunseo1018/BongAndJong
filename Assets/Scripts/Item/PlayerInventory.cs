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

    public bool AddItem(ItemData newItem)
    {
        if(items.Count >= maxSlots) return false;
       
        items.Add(newItem); ;
        InventoryUI.instance.UpdateInventoryDisplay(items);
        return true;
    }
}
