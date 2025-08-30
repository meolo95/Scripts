using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LinkedUI : MonoBehaviour
{
    public float openTime;
    public UIBasic[] linkedBack;
    public GameObject blocker;
    public void OnEnable()
    {
        foreach (var backs in linkedBack)
        {
            backs.Open(0f, 0f, openTime);
        }

        if (blocker != null)
        {
            blocker.SetActive(true);
        }

        //IngameUIManager.Instance.Block(true);
    }
    public void OnDisable()
    {
        foreach (var backs in linkedBack)
        {
            backs.Close(0f, 0f, openTime);
        }
        if (blocker != null)
        {
            blocker.SetActive(false);
        }
        //IngameUIManager.Instance.Block(false);
    }
}
