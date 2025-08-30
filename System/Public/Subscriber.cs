using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class Subscriber : MonoBehaviour
{
    public int targetPublisherID;

    public TextMeshProUGUI text;

    public void Start()
    {
        AllocationManager.Instance.RegisterSubs(this);
    }



    public void SetText(int input)
    {
        text.text = input.ToString();
    }
}
