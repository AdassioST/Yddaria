using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootDrops : MonoBehaviour
{
    public GameObject ItemLootDrop;
    public List<ItemLoot> lootList = new List<ItemLoot>();

    ItemLoot GetDroppedItem()
    {
        int randomNumber = Random.Range(1, 101);

        List<ItemLoot> possibleItems = new List<ItemLoot>();

        foreach (ItemLoot item in lootList)
        {
            if (randomNumber <= item.dropChance)
            { 
                possibleItems.Add(item);
            }
        }

        if(possibleItems.Count > 0) 
        { 
            //ADD Randomness

            ItemLoot droppedItem = possibleItems[Random.Range(0, possibleItems.Count)];
            return droppedItem;
        }

        Debug.Log("No loot dropped");
        return null;
    }

    public void SpawnLoot(Vector3 spawnPos, float dropForce, Vector2 dropDirection)
    {
        ItemLoot droppedItem = GetDroppedItem();

        if (droppedItem != null)
        {
            GameObject ItemLootGameObject = Instantiate(ItemLootDrop, spawnPos, Quaternion.identity);

            ItemLootGameObject.GetComponent<SpriteRenderer>().sprite = droppedItem.lootSprite;

            //ADD Drop Effects

            ItemLootGameObject.GetComponent<Rigidbody2D>().AddForce(dropForce * dropDirection, ForceMode2D.Impulse);
        }

        else
        {
            SpawnLoot(spawnPos, dropForce, dropDirection);
        }

    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
