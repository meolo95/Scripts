using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AllocationManager : MonoBehaviour
{
    public static AllocationManager Instance;


    public Dictionary<int, IUIAllocator> uiMap = new Dictionary<int, IUIAllocator>();
    public Dictionary<int, Subscriber> subMap = new Dictionary<int, Subscriber>();


    public void Awake()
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


    public void RegisterAlllocator(IUIAllocator allocator)
    {
        uiMap.Add(allocator.GetAllocatorID(), allocator);
    }
    public void RegisterSubs(Subscriber sub)
    {
        subMap.Add(sub.targetPublisherID, sub);
    }



    public Subscriber GetSubs(int id)
    {
        return subMap[id];
    }
    public UIBasic GetUI(int id)
    {
        return uiMap[id].GetUI();
    }

}
