using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ShowGrave : MonoBehaviour
{
    [SerializeField] GameObject scroll;
    [SerializeField] GameObject Content;
    [SerializeField] GameObject[] Card;
    [SerializeField] TextMeshProUGUI number;

    private void Awake()
    {
    }
    private void Update()
    {
        number.text = CardManager.Instance.Graveyard.Count.ToString();
    }


    public void TextUpdate()
    {
        number.text = CardManager.Instance.Graveyard.Count.ToString();
    }

    public void Show()
    {
        scroll.SetActive(true);
        for (int i = 0; i < Card.Length; i++)
        {
            Card[i].SetActive(false);
        }
        for (int i = 0; i < CardManager.Instance.Graveyard.Count; i++)
        {
            CardUI cardUI = Card[i].GetComponent<CardUI>();
            cardUI.SetUp(CardManager.Instance.Graveyard[i]);
            Card[i].transform.SetParent(Content.transform);
        }
    }

    public void OnClickGraveExit()
    {
        scroll.SetActive(false);
    }
}
