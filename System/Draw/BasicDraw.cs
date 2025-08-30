using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;


public interface IDraw
{
    void Draw(CardManager cardM, Property property);
}

public class BasicDraw : MonoBehaviour, IDraw
{
    //protected Property card;
    public virtual void Draw(CardManager cardM, Property property)
    {
        if (cardM.Hand.Count < 10)
        {
            cardM.Deck.Remove(property);
            Property Card = property;
        }

    }
}

public class DrawToHand : BasicDraw
{
    public override void Draw(CardManager cardM, Property property)
    {
        base.Draw(cardM, property);
        if (cardM.Hand.Count < 10)
        {
            Property Card = property;
            GameObject Cards = ObjectPool.Instance.Pull("CardBoard", new Vector3(-7f, -3.5f, 1f), new Vector3(0f, 0f, 0f), Quaternion.identity);
            Cards.GetComponent<CardOrder>().SetRender(cardM.order());
            CardStructure cardStructure = Cards.GetComponent<CardStructure>();


            //ActionQueueManager.Instance.EnqueueVoidAction(() => cardStructure.FadeBack());
            cardStructure.FadeBack();
            cardStructure.SetUp(Card, Card.DrawActive ? false : true);
            if (!cardStructure.DrawActive)
            {
                cardStructure.OpInvoke(0.4f, true);
                cardM.Hand.Add(cardStructure);
                //cardM.HandObject.Add(Cards.GetComponent<CardObject>());
                //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.HandObject.Add(Cards.GetComponent<CardObject>()), 0.1f);
                cardM.SetObjectIndex(cardStructure);
            }
            else
            {

                //cardStructure.OpInvoke(0f, true);
                cardStructure.OpInvoke(0f, false);
                cardM.Hand.Add(cardStructure);
                //cardM.HandObject.Add(Cards.GetComponent<CardObject>());
                //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.HandObject.Add(Cards.GetComponent<CardObject>()), 0.1f);


                //cardM.SetObjectIndex(cardStructure);
                cardM.CardPlay(cardStructure);

                //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardStructure.obj.move.BasicMoveRandom(cardM.createTrs, 0.5f), 0.5f);
                //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.GoToExtinction(cardStructure, 0.5f), 0.5f);
                //cardStructure.Active(null, PlayerManager.Instance.pStructure);
                //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.GoToExtinction(cardStructure, 1f), 0.2f);

            }

            ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.Play("CardDrawing"));

            GlobalEventManager.Instance.OnDraw(property);
        }
    }

    void EnQueueCardDraw(CardManager cardM, CardStructure cardStructure)
    {
        GameObject Cards = ObjectPool.Instance.Pull("CardBoard", new Vector3(-7f, -3.5f, 1f), Quaternion.identity);
        Cards.GetComponent<CardOrder>().SetRender(cardM.order());
    }

}
