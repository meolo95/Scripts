using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GetRandFromElement", menuName = "AbActive/GetRandFromElement")]
public class GetRandFromElement : OpenSelect
{
    public override void Activate(int num)
    {
        CardManager.Instance.selector.Setup(RandomCards(CardManager.Instance.propertySO.GetElementalList(elementType), cardLength, num), AddType.AddToHand, DeleteType.None);
    }
}
