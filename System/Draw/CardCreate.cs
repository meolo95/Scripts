using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICreate
{
    void Create(CardManager cardM, Property property, int enforce);



    CardStructure CreatedCard(CardManager cardM, Property property);
}

public class CardCreate : MonoBehaviour, ICreate
{
    //protected Property card;
    public virtual void Create(CardManager cardM, Property property, int enforce)
    {
        Property Card = property;
        if (cardM.Hand.Count < 10)
        {
            GameObject Cards = ObjectPool.Instance.Pull("CardBoard", new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, 0f), Quaternion.identity);
            Cards.GetComponent<CardOrder>().SetRender(cardM.order());
            CardStructure cardStructure = Cards.GetComponent<CardStructure>();
            cardStructure.FadeBack();
            cardStructure.SetUp(Card);
            cardStructure.AddSetUp(enforce);
            cardStructure.OpInvoke(0f, true);
            cardM.Hand.Add(cardStructure);
            //cardM.HandObject.Add(Cards.GetComponent<CardObject>());
            //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.HandObject.Add(Cards.GetComponent<CardObject>()), 0.1f);
            cardM.SetObjectIndex(cardStructure);
            //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.HandObject.Add(Cards.GetComponent<CardObject>()), 0.1f);


        }
    }

    public virtual CardStructure CreatedCard(CardManager cardM, Property property)
    {
        Property Card = property;
        if (cardM.Hand.Count < 10)
        {
            GameObject Cards = ObjectPool.Instance.Pull("CardBoard", new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, 0f), Quaternion.identity);
            Cards.GetComponent<CardOrder>().SetRender(cardM.order());
            CardStructure cardStructure = Cards.GetComponent<CardStructure>();
            cardStructure.FadeBack();
            cardStructure.SetUp(Card);
            //cardStructure.AddSetUp(enforce);
            cardStructure.OpInvoke(0f, true);
            cardM.Hand.Add(cardStructure);
            //cardM.HandObject.Add(Cards.GetComponent<CardObject>());
            //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.HandObject.Add(Cards.GetComponent<CardObject>()), 0.1f);
            cardM.SetObjectIndex(cardStructure);
            GlobalEventManager.Instance.OnCardCreate(Card);
            return cardStructure;
            //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.HandObject.Add(Cards.GetComponent<CardObject>()), 0.1f);

        }

        return null;
    }
}

public class CardCreateToGrave : CardCreate, ICreate
{
    public override void Create(CardManager cardM, Property property, int enforce)
    {
        Property Card = property;
        GameObject Cards = ObjectPool.Instance.Pull("CardBoard", new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, 0f), Quaternion.identity);
        Cards.GetComponent<CardOrder>().SetRender(cardM.order());
        CardStructure cardStructure = Cards.GetComponent<CardStructure>();
        cardStructure.FadeBack();
        cardStructure.SetUp(Card);
        cardStructure.AddSetUp(enforce);

        cardStructure.OpInvoke(0f, false);
        cardM.Graveyard.Add(property);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.Poping(Cards), 0.4f);
        cardM.GoToGrave(cardStructure, 0.1f);

    }

    public override CardStructure CreatedCard(CardManager cardM, Property property)
    {
        Property Card = property;
        GameObject Cards = ObjectPool.Instance.Pull("CardBoard", new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, 0f), Quaternion.identity);
        Cards.GetComponent<CardOrder>().SetRender(cardM.order());
        CardStructure cardStructure = Cards.GetComponent<CardStructure>();
        cardStructure.FadeBack();
        cardStructure.SetUp(Card);
        //cardStructure.AddSetUp(enforce);

        cardStructure.OpInvoke(0f, false);
        cardM.Graveyard.Add(property);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.Poping(Cards), 0.4f);
        cardM.GoToGrave(cardStructure, 0.1f);

        GlobalEventManager.Instance.OnCardCreate(Card);
        return cardStructure;
    }

}

public class CardCreateToDeck : CardCreate, ICreate
{
    public override void Create(CardManager cardM, Property property, int enforce)
    {
        Property Card = property;
        GameObject Cards = ObjectPool.Instance.Pull("CardBoard", new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, 0f), Quaternion.identity);
        Cards.GetComponent<CardOrder>().SetRender(cardM.order());
        CardStructure cardStructure = Cards.GetComponent<CardStructure>();
        cardStructure.FadeBack();
        cardStructure.SetUp(Card);
        cardStructure.AddSetUp(enforce);
        cardStructure.OpInvoke(0f, false);
        cardM.Deck.Add(property);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.Poping(Cards), 0.4f);
        cardM.GoToDeck(cardStructure, 0.1f);

    }

    public override CardStructure CreatedCard(CardManager cardM, Property property)
    {
        Property Card = property;
        GameObject Cards = ObjectPool.Instance.Pull("CardBoard", new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, 0f), Quaternion.identity);
        Cards.GetComponent<CardOrder>().SetRender(cardM.order());
        CardStructure cardStructure = Cards.GetComponent<CardStructure>();
        cardStructure.FadeBack();
        cardStructure.SetUp(Card);
        //cardStructure.AddSetUp(enforce);
        cardStructure.OpInvoke(0f, false);
        cardM.Deck.Add(property);
        cardM.Shuffle();

        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.Poping(Cards), 0.4f);
        cardM.GoToDeck(cardStructure, 0.1f);
        GlobalEventManager.Instance.OnCardCreate(Card);
        return cardStructure;
    }


}
