using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "SetCost", menuName = "AbActive/Card/SetCost")]
public class SetCost : AbActive
{

    public bool isDuringBattle;
    public bool isSet;

    public override int InterNumber(int input)
    {
        return input;
    }
    public override void Activate(int num)
    {
        CardStructure card = CardManager.Instance.GetHand();
        if (card == null)
        {
            return;
        }
        Property temp = card.property;

        if (isSet)
        {
            if (isDuringBattle)
            {
                card.SetCost(num, true);
            }
            else
            {
                card.SetCost(num);
            }
        }
        else
        {
            if (isDuringBattle)
            {
                card.AddCost(num, true);
            }
            else
            {
                card.AddCost(num);
            }
        }

    }
}
