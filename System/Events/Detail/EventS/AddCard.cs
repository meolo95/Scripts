using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "AddCard", menuName = "Events/AddCard")]
public class AddCard : BasicEvent
{
    public Property property;

    public override bool Activate(int input)
    {
        ReinforceManager.Instance.AddCard(property);

        return true;
    }

    public override string Setup(int input)
    {
        return "+" + LocalizationManager.GetLocalizedText(property.Name) + "+";
    }

    public override Property ReturnCard()
    {
        return property;
    }

}

