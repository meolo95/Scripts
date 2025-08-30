using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "ItemList", menuName = "ItemSO/ItemList")]
public class ItemList : ScriptableObject
{
    public BasicItem[] items;

    public BasicItem GetItemById(int id)
    {
        foreach (BasicItem item in items)
        {
            if (item.itemNumber == id)
                return item;
        }
        return null;
    }
}
