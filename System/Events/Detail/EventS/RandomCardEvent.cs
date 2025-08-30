using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CardEventType { change, reinforce, remove, add}

[System.Serializable]
[CreateAssetMenu(fileName = "RandomCardEvent", menuName = "Events/RandomCardEvent")]
public class RandomCardEvent : BasicEvent
{
    public CardEventType type;
    Property card;

    public bool isNonText;

    public override bool Activate(int input)
    {
        int max = 1;
        if (isNonText)
        {
            max = input;
        }
        for (int i = 0; i < max; i++)
        {
            if (isNonText)
            {
                SetCard();
            }

            if (card == null)
            {
                break;
            }

            switch (type)
            {
                case CardEventType.change:
                    ReinforceManager.Instance.CardChange(card);
                    break;
                case CardEventType.remove:
                    ReinforceManager.Instance.CardRemove(card);
                    break;
                case CardEventType.reinforce:
                    ReinforceManager.Instance.CardReinforce(card);
                    break;
                case CardEventType.add:
                    ReinforceManager.Instance.AddCard(card);
                    break;
            }

        }

        


        return true;
    }

    public override string Setup(int input)
    {
        SetCard();
        if (card == null)
        {
            return "+None!!+";
        }
        return "+" + LocalizationManager.GetLocalizedText(card.Name) + "+";
    }

    public override Property ReturnCard()
    {
        if (!isNonText)
        {
            if (card == null)
            {
                return null;
            }

            return card;
        }
        else
        {
            return null;
        }
    }

    void SetCard()
    {
        switch (type)
        {
            case CardEventType.change:
                card = StageManager.Instance.selector.RandomCardFromOrigin();
                break;
            case CardEventType.remove:
                card = StageManager.Instance.selector.RandomCardFromOrigin();
                break;
            case CardEventType.reinforce:
                card = StageManager.Instance.selector.RandomCardFromOriginEnforce();
                break;
            case CardEventType.add:
                card = StageManager.Instance.selector.GetRandomCard();
                break;
        }
    }


}