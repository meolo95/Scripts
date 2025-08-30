using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SelectedCard
{
    public CardUI selectedCard;

    CardUI card;

    public void CardSelect(CardUI card)
    {
        this.card = card;
    }

    Sequence sequence;

    public void CardReinforce(Property property)
    {
        sequence = DOTween.Sequence();
        selectedCard.SetUp(property);
        selectedCard.Reinforce();

        sequence.AppendCallback(() => selectedCard.render.OpenScale(0.5f));
        sequence.AppendCallback(() => selectedCard.render.CardReinforce());
        sequence.AppendInterval(1f);
        sequence.AppendCallback(() => selectedCard.render.CloseScale(0.5f));
    }
}
