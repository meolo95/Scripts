using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardMoney : MonoBehaviour
{
    public TextMeshProUGUI money;

    public void OnEnable()
    {
        SetUp();
    }


    public void SetUp()
    {
        
        int input = transform.parent.GetComponent<CardUI>().property.money * 10;
        money.text = "$" + input.ToString();
    }
}
