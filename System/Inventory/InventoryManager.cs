using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public GameObject InventoryPanel;
    bool isOn;

    public List<BasicItem> inventory = new List<BasicItem>();

    public ItemUI[] UIs;
    public Stack<ItemUI> EmptyUIs = new Stack<ItemUI>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        

    }

    public void SetUp()
    {
        foreach (var item in UIs)
        {
            EmptyUIs.Push(item);
        }
    }


    public void EmptySlot(ItemUI UI, BasicItem item)
    {
        inventory.Remove(item);
        EmptyUIs.Push(UI);
    }


    public void GetItem(BasicItem Item)
    {
        if (EmptyUIs.Count > 0)
        {
            inventory.Add(Item);
            var ui = EmptyUIs.Pop();
            ui.SetUp(Item);
        }
    }

    public void OnClickInventory()
    {
        if (!isOn)
        {
            InventoryPanel.SetActive(true);
            isOn = true;
        }
        else
        {
            InventoryPanel.SetActive(false);
            isOn = false;
        }
    }
}
