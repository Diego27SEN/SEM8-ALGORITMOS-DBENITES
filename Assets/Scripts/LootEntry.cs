using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

[System.Serializable]
public class LootEntry
{
 
    public ItemQuality quality;

    [TableList]
    public List<ItemData> items;
}