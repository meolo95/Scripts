using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu (fileName = "GetRandFromDeck", menuName = "AbActive/GetRandFromDeck")]
public class GetRandFromDeck : OpenSelect
{
    public bool isSelect;
    public override void Activate(int num)
    {
        if (isSelect)
        {
            CardManager.Instance.selector.OpenFromManuPanel(AddType.AddToHand, DeleteType.None);
        }
        else
        {
            CardManager.Instance.selector.Setup(RandomCards(CardManager.Instance.Deck, cardLength, num), AddType.AddToHand, DeleteType.None);
        }
    }
}
