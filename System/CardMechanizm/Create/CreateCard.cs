using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GetCardType { ByElemental, ByCost, ByTier, ByType, Random, Property, PropertyList}

public enum GetCardTo { ToHand, ToDeck, ToGrave}

[System.Flags]
public enum CardCreationOptions
{
    None = 0,
    CostChanged = 1 << 0,   // 0100
    Extinction = 1 << 1,     // 1000
    Enforced = 1 << 2
}



[System.Serializable]
[CreateAssetMenu(fileName = "CreateCard", menuName = "AbActive/Card/CreateCard")]
public class CreateCard : AbActive
{
    public GetCardType getType;
    public GetCardTo getTo;
    public CardCreationOptions option;

    public bool isDuringBattle;
    public bool isSet;
    public int addCost;
    public int enforceInput;

    [SerializeField] private PropertySO so;



    [SerializeField] private int createCost;
    [SerializeField] private int tierNumber;
    [SerializeField] private CardType cardType;
    [SerializeField] private Property property;
    [SerializeField] private Property[] properties;




    public override void Activate(int num)
    {

        for (int i = 0; i < num; i++)
        {
            CreateNewCard();
        }

    }


    void CreateNewCard()
    {
        Property temp = SelectCard();
        if (temp == null)
        {
            Debug.LogWarning("CreateCard: 선택된 카드가 null입니다.");
            return;
        }

        Property newTemp = Instantiater.Instance.CardInstantiate(temp);

        // 옵션 처리
        ApplyOptions(newTemp);

        // 카드 배치
        switch (getTo)
        {
            case GetCardTo.ToHand:
                CardManager.Instance.CreateCard(newTemp);
                break;

            case GetCardTo.ToDeck:
                CardManager.Instance.CreateCardToDeck(newTemp);
                break;

            case GetCardTo.ToGrave:
                CardManager.Instance.CreateCardToGrave(newTemp);
                break;
        }
    }

    Property SelectCard()
    {
        switch (getType)
        {
            case GetCardType.ByElemental:
                return so.GetElementalRandomCard(elementType);

            case GetCardType.ByCost:
                return so.GetMoreCostRandomCard(createCost);

            case GetCardType.ByTier:
                return so.GetMoreTierRandomCard(tierNumber);

            case GetCardType.ByType:
                return so.GetCardTypeRandomCard(cardType);

            case GetCardType.Random:
                return so.GetRandomCard();

            case GetCardType.Property:
                return property;

            case GetCardType.PropertyList:
                return so.GetProperty(properties[Utils.GetRandomIndex(0, properties.Length)]);

            default:
                return null;
        }
    }

    void ApplyOptions(Property card)
    {
        if ((option & CardCreationOptions.CostChanged) != 0)
        {
            int newCost = isSet ? addCost : card.Cost + addCost;

            if (isDuringBattle)
            {
                card.Cost = newCost;
                card.SetCostOnlyTurn(false);
            }
            else
            {
                card.TempCost = newCost;
                card.SetCostOnlyTurn(true);
            }
        }

        if ((option & CardCreationOptions.Extinction) != 0)
        {
            card.isExtiction = true;
        }

        if ((option & CardCreationOptions.Enforced) != 0)
        {
            card.enforce += enforceInput;
        }
    }

}
