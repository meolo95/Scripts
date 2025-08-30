using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "AddTierCard", menuName = "Events/AddTierCard")]
public class AddTierCard : BasicEvent
{
    Property property;

    public override bool Activate(int input)
    {
        ReinforceManager.Instance.AddCard(property);

        return true;
    }

    public override string Setup(int input)
    {
        SetCard(input);
        return "+" + LocalizationManager.GetLocalizedText(property.Name) + "+";
    }

    public override Property ReturnCard()
    {
        return property;
    }

    void SetCard(int tier)
    {
        property = StageManager.Instance.selector.GetRandomCardOverTier(tier);
    }
}

