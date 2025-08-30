using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IUIAllocator
{
    public int GetAllocatorID();
    public UIBasic GetUI();
}

public class UIAllocator : MonoBehaviour, IUIAllocator
{
    public UIBasic ui;

    public int allocatorID;

    public int GetAllocatorID()
    {
        return allocatorID;
    }

    public UIBasic GetUI()
    {
        return ui;
    }

    public void Start()
    {
        AllocationManager.Instance.RegisterAlllocator(this);
    }

}
