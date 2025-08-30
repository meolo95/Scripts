using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GetProperties", menuName = "AbActive/GetProperties")]
public class GetProperties : OpenSelect
{
    public List<Property> properties;
    public override void Activate(int num)
    {

        CardManager.Instance.selector.Setup(RandomCards(properties, cardLength, num), AddType.AddToHand, DeleteType.None);
    }
}
