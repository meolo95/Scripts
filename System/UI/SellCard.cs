using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SellCard
{
    List<Property> sellingCard = new List<Property>();

    public void AddCard(Property property)
    {
        sellingCard.Add(property);
    }
    
    public void SellItAll()
    {
        int sum = 0;

        foreach (Property property in sellingCard)
        {
            sum += property.money * 10;
        }

        if (StageManager.Instance.Moneys.Money >= sum)
        {
            foreach (Property property in sellingCard)
            {
                StageManager.Instance.selector.SellCard(property);
            }
        }
    }

}
