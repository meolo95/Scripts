using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShowOriginDeck : MonoBehaviour
{
    [SerializeField] GameObject scroll;
    [SerializeField] GameObject Content;
    [SerializeField] GameObject[] Card;

    public bool isOn;

    private void Update()
    {

    }

    public void OnClickDeck()
    {
        if (!isOn)
        {
            scroll.SetActive(true);
            ShowOn();
            isOn = true;
        }
        else
        {
            scroll.SetActive(false);
            isOn = false;
        }

    }

    void ShowOn()
    {
        for (int i = 0; i < Card.Length; i++)
        {
            Card[i].SetActive(false);
        }
        for (int i = 0; i < StageManager.Instance.OriginBase().Count; i++)
        {
            CardUI cardUI = Card[i].GetComponent<CardUI>();
            cardUI.SetUp(StageManager.Instance.OriginBase()[i]);
        }
    }


}
