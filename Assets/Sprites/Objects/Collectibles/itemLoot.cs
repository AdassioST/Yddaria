using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]

public class ItemLoot : ScriptableObject
{
    public Sprite lootSprite;
    public string lootName;
    public int dropChance;

    public ItemLoot(string lootName, int dropChance, Sprite lootSprite)
    {
        this.lootSprite = lootSprite;
        this.lootName = lootName;
        this.dropChance = dropChance;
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
