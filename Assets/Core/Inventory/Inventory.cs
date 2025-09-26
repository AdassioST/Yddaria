using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public List<InventoryItem> inventory = new List<InventoryItem>();

    private void OnEnable()
    {
        Item.OnItemCollected += Add;
    }

    public void Add(ItemData itemData)
    {
        InventoryItem inventoryItem = new InventoryItem(itemData);
        inventory.Add(inventoryItem);
        Debug.Log(inventory);
    }

    public void Remove(ItemData itemData)
    {
        InventoryItem inventoryItem = new InventoryItem(itemData);
        inventory.Remove(inventoryItem);
    }

}
