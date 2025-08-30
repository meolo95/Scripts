using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class CardRender
{
    [SerializeField] SpriteRenderer cardSprite;
    [SerializeField] TextMeshPro cost;
    [SerializeField] new TextMeshPro name;
    //[SerializeField] TextMeshPro enforceText;
    [SerializeField] SpriteRenderer backGroundSprite;

    [SerializeField] SpriteRenderer TierJem;


    public void Setup(Property property)
    {
        cardSprite.sprite = property.Sprite;

        SetCost(property.Cost, property.IsCostChanged());



        if (property.enforce != 0)
        {
            name.text = LocalizationManager.GetLocalizedText(property.Name) + "+" + property.enforce.ToString();
        }
        else
        {
            name.text = LocalizationManager.GetLocalizedText(property.Name);
        }

        backGroundSprite.sprite = property.CardBackGround;
        TierJem.sprite = property.TierJem;

    }


    public void SetCost(int input, int colored = 0)
    {

        cost.text = input.ToString();
        
        if (colored == 0)
        {
            cost.color = Color.white;
        }
        else if (colored == 1)
        {
            cost.color = Color.green;
        }
        else
        {
            cost.color = Color.red;
        }
    }
}
