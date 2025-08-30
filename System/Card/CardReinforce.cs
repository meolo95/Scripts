using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardReinforce : MonoBehaviour
{
    public static CardReinforce Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {

            foreach (var card in LoadOutManager.Instance.OwnCards)
            {
                Reinforce(card);
            }
        }
    }

    public void Reinforce(Property card)
    {
        card.Reinforce(1);
        LoadOutManager.Instance.OutSave();
    }

    public void SynthesisCard(Property card)
    {
        if (SynthesisableCard(card) != null)
        {
            LoadOutManager.Instance.OwnCards.Remove(SynthesisableCard(card));
            Reinforce(card);
        }
        else
        {

        }
    }

    public Property SynthesisableCard(Property card)
    {
        foreach (var cards in LoadOutManager.Instance.OwnCards)
        {
            if (card != cards)
            {
                if (card.cardNumber == cards.cardNumber)
                {
                    if (card.enforce == cards.enforce)
                    {
                        return cards;
                    }
                }
            }
        }
        return null;
    }
}
