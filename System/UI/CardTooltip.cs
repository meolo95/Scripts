using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardTooltip : MonoBehaviour
{
    public GameObject[] cardObjects;
    public CardUI[] cards;

    public void Getter(List<Property> properties)
    {
        foreach (var obj in cardObjects)
        {
            obj.SetActive(false);
        }

        foreach (var ui in cards)
        {
            ui.gameObject.SetActive(false);
        }

        for (int i  = 0; i < properties.Count; i++)
        {
            cards[i].SetUp(properties[i]);
            cardObjects[i].SetActive(true);
        }
    }
}
