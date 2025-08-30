using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public interface IAbandon
{
    void Abandon(CardManager cardM, CardStructure card, Property property, bool isCarded);
}
public class BasicAbandon : IAbandon
{
    public void Abandon(CardManager cardM, CardStructure card, Property property, bool isCarded) 
    {
        if (isCarded)
        {
            

            if (property.DevotionActive)
            {
                cardM.CardPlay(card, true);
                GlobalEventManager.Instance.OnCardAbandon(card.property);
                return;
            }

            if (property.AbandonActive)
            {
                cardM.CardPlay(card, true);
                GlobalEventManager.Instance.OnCardAbandon(card.property);
                return;
            }

            card.OpInvoke(0f, false);
            cardM.Hand.Remove(card);
            //ActionQueueManager.Instance.EnqueueVoidAction(() => cardM.HandObject.Remove(card.obj));
            cardM.DeleteObjectIndex(card);

            if (property.isTemporary)
            {
                cardM.GoToExtinction(card);
                return;
            }

            cardM.Graveyard.Add(property);
            cardM.GoToGrave(card, 0.05f);
            if (isCarded)
            {
                GlobalEventManager.Instance.OnCardAbandon(card.property);
            }

        }
        else
        {
            if (property.AbandonActive)
            {
                cardM.CardPlay(card);
                GlobalEventManager.Instance.OnCardAbandon(card.property);
                return;
            }

            card.OpInvoke(0f, false);
            cardM.Hand.Remove(card);
            //ActionQueueManager.Instance.EnqueueVoidAction(() => cardM.HandObject.Remove(card.obj));
            cardM.DeleteObjectIndex(card);

            if (property.isTemporary)
            {
                cardM.GoToExtinction(card);
                return;
            }

            cardM.Graveyard.Add(property);
            cardM.GoToGrave(card, 0.05f);
            if (isCarded)
            {
                GlobalEventManager.Instance.OnCardAbandon(card.property);
            }


        }



    }
}
