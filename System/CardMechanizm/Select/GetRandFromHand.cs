using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GetRandFromHand", menuName = "AbActive/GetRandFromHand")]
public class GetRandFromHand : OpenSelect
{
    public override void Activate(int num)
    {
        List<Property> temp = new List<Property>();

        foreach (var card in CardManager.Instance.Hand)
        {
            temp.Add(card.property);
        }

        CardManager.Instance.selector.Setup(RandomCards(temp, cardLength, num), AddType.AddToHand, DeleteType.None);
    }
}
