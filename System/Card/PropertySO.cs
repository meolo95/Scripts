using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.XR;
using UnityEditor;


[CreateAssetMenu(fileName = "PropertySO", menuName = "Scriptable Object/PropertySO")]
public class PropertySO : ScriptableObject
{
    public Property[] Property;

    public CardSprites cardSprites;

    public Sprite fireS;
    public Sprite waterS;
    public Sprite windS;
    public Sprite lightningS;
    public Sprite earthS;
    public Sprite normalS;
    public Sprite noneS;

    //public string cardName = "Card";
    public Property GetProperty (Property property, int enforce = 0)
    {
        Property temp = new Property();
        temp = property.CloneProperty();
        temp.enforce = enforce;
        return temp;
    }
    
    public Property[] GetProperties()
    {
        return Property.Where(p => p.propertyType == PropertyType.Property).ToArray();
    }


    private void OnValidate()
    {
        for (int i = 0; i < Property.Length; i++)
        {





#if UNITY_EDITOR
            // 변경된 오브젝트 표시

            if (Property[i].propertyType == PropertyType.Property)
            {
                //Property[i].CardNumber = i;
            }
            else
            {
                //Property[i].CardNumber = i * -1;
            }
            Property[i].SetCardBoard(SetSprite(Property[i].cardElemental), SetUISprite(Property[i].cardElemental), SetJemSprite(Property[i].tier));
            Property[i].money = Property[i].tier * 5;
            Property[i].volume = Property[i].tier + 3;
            //Property[i].name = cardName;
            EditorUtility.SetDirty(Property[i]);
#endif
        }

    }

    void Nothing()
    {
        int i = 0;
        switch (Property[i].cardElemental)
        {
            case ElementType.Fire:
                Property[i].sprite = fireS;
                break;
            case ElementType.Water:
                Property[i].sprite = waterS;
                break;
            case ElementType.Wind:
                Property[i].sprite = windS;
                break;
            case ElementType.Lightning:
                Property[i].sprite = lightningS;
                break;
            case ElementType.Earth:
                Property[i].sprite = earthS;
                break;
            case ElementType.Normal:
                Property[i].sprite = normalS;
                break;

        }
    }


    public Color SetColor(ElementType type)
    {
        switch (type)
        {
            case ElementType.Normal:
                //backGroundSprite.sprite = silv;
                return new Color(0.5f, 0.5f, 0.5f); // Gray
            case ElementType.Fire:
                //backGroundSprite.sprite = gold;
                return new Color(1, 0, 0); // Red
            case ElementType.Wind:
                //backGroundSprite.sprite = silv;
                return new Color(0.71f, 0.89f, 0.90f); // Sky Blue (182, 226, 229)
            case ElementType.Water:
                //backGroundSprite.sprite = gold;
                return new Color(0.00f, 0.28f, 1.00f); // Blue (0, 72, 255)
            case ElementType.Lightning:
                //backGroundSprite.sprite = gold;
                return new Color(1.00f, 0.96f, 0.00f); // Yellow (255, 245, 0)
            case ElementType.Earth:
                //backGroundSprite.sprite = bronz;
                return new Color(1.00f, 0.67f, 0.26f); // Brown (255, 171, 66)
            case ElementType.All:
                // No color change for All
                break;
        }
        return new Color(1.00f, 1.00f, 1.00f);
    }
    public Sprite SetSprite(ElementType type)
    {
        switch (type)
        {
            case ElementType.Normal:
                return cardSprites.normal;
            case ElementType.Fire:
                return cardSprites.fire;
            case ElementType.Wind:
                return cardSprites.wind;
            case ElementType.Water:
                return cardSprites.water;
            case ElementType.Lightning:
                return cardSprites.lightning;
            case ElementType.Earth:
                return cardSprites.earth;
            case ElementType.All:
                // No color change for All
                break;
        }
        return cardSprites.normal;
    }
    public Sprite SetUISprite(ElementType type)
    {
        switch (type)
        {
            case ElementType.Normal:
                return cardSprites.UInormal;
            case ElementType.Fire:
                return cardSprites.UIfire;
            case ElementType.Wind:
                return cardSprites.UIwind;
            case ElementType.Water:
                return cardSprites.UIwater;
            case ElementType.Lightning:
                return cardSprites.UIlightning;
            case ElementType.Earth:
                return cardSprites.UIearth;
            case ElementType.All:
                // No color change for All
                break;
        }
        return cardSprites.UInormal;
    }

    public Sprite SetJemSprite(int tier)
    {
        return cardSprites.tiers[tier];
    }

    public Property[] GetFilteredProperties()
    {
        return Property.Where(p => p.isPackable && p.unLock <= LoadOutManager.Instance.progresser.GetUnlockLevel()).ToArray();
    }


    public Property GetPropertyByCardNumber(int cardNumber)
    {
        foreach (Property property in Property)
        {
            if (property.cardNumber == cardNumber)
            {
                return GetProperty(property);
            }
        }
        return null;
    }

    public Property GetPropertyByCardNumber(int cardNumber, int enforce)
    {
        foreach (Property property in Property)
        {
            if (property.cardNumber == cardNumber)
            {
                Property temp = GetProperty(property, enforce);
                temp.enforce = enforce;
                return temp;
            }
        }
        return null;
    }

    private IEnumerable<Property> GetAvailableProperties()
    {
        return Property.Where(p => p.isPackable && p.unLock <= LoadOutManager.Instance.progresser.GetUnlockLevel());
    }

    public Property GetCardTypeRandomCard(CardType type)
    {
        var Cards = GetAvailableProperties().Where(p => p.cardType == type);

        if (!Cards.Any())
            return null;

        return GetProperty(Cards.ElementAt(Utils.GetRandomIndex(0, Cards.Count())));
    }

    public Property GetElementalRandomCard(ElementType elemental)
    {
        var Cards = GetAvailableProperties().Where(p => p.cardElemental == elemental);

        if (!Cards.Any())
            return null;

        return GetProperty(Cards.ElementAt(Utils.GetRandomIndex(0, Cards.Count())));
    }

    public Property GetRandomCard()
    {
        var packableProperties = GetAvailableProperties();

        if (!packableProperties.Any())
            return null;

        return GetProperty(packableProperties.ElementAt(Utils.GetRandomIndex(0, packableProperties.Count())));
    }

    public Property GetTierRandomCard(int tier)
    {
        var Cards = GetAvailableProperties().Where(p => p.tier == tier);

        if (!Cards.Any())
            return null;

        return GetProperty(Cards.ElementAt(Utils.GetRandomIndex(0, Cards.Count())));
    }

    public Property GetMoreTierRandomCard(int tier)
    {
        var Cards = GetAvailableProperties().Where(p => p.tier >= tier);

        if (!Cards.Any())
            return null;

        return GetProperty(Cards.ElementAt(Utils.GetRandomIndex(0, Cards.Count())));
    }

    public Property GetCostRandomCard(int cost)
    {
        var Cards = GetAvailableProperties().Where(p => p.Cost == cost);

        if (!Cards.Any())
            return null;

        return GetProperty(Cards.ElementAt(Utils.GetRandomIndex(0, Cards.Count())));
    }

    public Property GetMoreCostRandomCard(int cost)
    {
        var Cards = GetAvailableProperties().Where(p => p.Cost >= cost);

        if (!Cards.Any())
            return null;

        return GetProperty(Cards.ElementAt(Utils.GetRandomIndex(0, Cards.Count())));
    }

    public List<Property> GetElementalList(ElementType elemental)
    {
        return GetAvailableProperties().Where(p => p.cardElemental == elemental).ToList();
    }

}


