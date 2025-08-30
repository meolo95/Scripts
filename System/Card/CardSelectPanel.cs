using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardSelectPanel
{
    //public CardUI[] selects;

    public ShowCards selectCards;

    public GameObject Blocker;
    public GameObject SelectPanel;

    
    
    public void OpenFromManuPanel(AddType add, DeleteType delete)
    {
        if (CardManager.Instance.Deck.Count == 0)
        {
            return;
        }


        if (TurnManager.Instance.turn == ETurn.Myturn)
        {
            WaitAction();
            IngameUIManager.Instance.ShowBattleMenuDeck(add, delete);
        }


    }

    public void Setup(List<Property> cards, AddType add, DeleteType delete)
    {// 자동 생성 or 재사용
        if (TurnManager.Instance.turn != ETurn.Myturn)
        {
            return;
        }
        selectCards.AddSetup(ClickType.BattleAdd);
        WaitAction();


        selectCards.SetUp(cards, ClickType.BattleAdd);
        var cardUIs = selectCards.GetCardUIs(cards.Count);

        for (int i = 0; i < cards.Count; i++)
        {
            //cardUIs[i].SetUp(cards[i]);
            cardUIs[i].AddSetUp(add, delete);
        }

        if (cards.Count == 0)
        {
            DeActive();
        }
    }

    

    public void DeActive()
    {
        IngameUIManager.Instance.CloseBattleMenuDeck();
        SelectPanel.SetActive(false);
        Blocker.SetActive(false);
        CallAction();
        //ActionQueueManager.Instance.EnqueueVoidAction(() => SelectPanel.SetActive(false));
    }



    public void WaitAction()
    {
        ActionQueueManager.Instance.EnqueueWaitForContinue();
    }

    public void CallAction()
    {
        ActionQueueManager.Instance.Continue();
    }
}
