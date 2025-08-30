using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemUI : ItemInfo
{

    public override void SetUp(BasicItem item)
    {
        gameObject.SetActive(true);
        this.item = item;
        image.sprite = item.sprite;
    }

    public void OnClickItem()
    {
        item.Active();
        DeActive();
    }
    
    public void DeActive()
    {
        InventoryManager.Instance.EmptySlot(this, item);
        item = null;
        image.sprite = null;
        gameObject.SetActive(false);
    }
}
