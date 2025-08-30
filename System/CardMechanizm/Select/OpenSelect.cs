using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;



public class OpenSelect : AbActive
{
    //public List<Property> cards = new List<Property> ();

    public int cardLength;

    public List<Property> RandomCards(List<Property> cards, int number, int enforce = 0)
    {
        List<Property> selectedCards = new List<Property>();
        HashSet<int> selectedIndices = new HashSet<int>(); // 이미 선택된 인덱스를 추적합니다.

        if (cards.Count > cardLength)
        {
            while (selectedCards.Count < number)
            {
                int temp = Utils.GetRandomIndex(0, cards.Count);

                // 이미 선택된 인덱스가 아니면 리스트에 추가합니다.
                if (!selectedIndices.Contains(temp))
                {
                    Property newTemp = Instantiater.Instance.CardInstantiate(cards[temp]);
                    //newTemp.enforce = enforce;
                    newTemp.SetReinforce(enforce);
                    selectedCards.Add(newTemp);
                    selectedIndices.Add(temp);
                }
            }
        }
        else
        {
            foreach (var card in cards)
            {
                Property newTemp = Instantiater.Instance.CardInstantiate(card);
                newTemp.SetReinforce(enforce);

                selectedCards.Add(newTemp);
                // selectedIndices는 여기선 필요 없을 수도 있음
                // 하지만 일관성을 위해 인덱스 추가 가능
                // selectedIndices.Add(cards.IndexOf(card));
            }
        }

        return selectedCards;
    }

    int findex;
    public Property FirstCard(List<Property> cards)
    {
        return cards[findex++];
    }
    int count;
    public Property LastCard(List<Property> cards)
    {
        return cards[cards.Count - 1 - count++];
    }

    

    public override void Activate(int num)
    {
        //CardManager.Instance.SelectPanel.SetActive(true);
        //CardManager.Instance.selects
        for (int i = 0; i < num; i++)
        {
            //CardManager.Instance.selects[i].SetUp(CardManager.Instance.Deck[0]);
        }
    }
    
    
}
