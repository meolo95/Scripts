using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public interface IPlay
{
    void Play(CardManager cardM, CardStructure cardStructure, PlayerManager pM, bool isAuto = false);
}
public class BasicPlay : MonoBehaviour, IPlay
{
    //protected Property Card;
    public virtual void Play(CardManager cardM, CardStructure cardStructure, PlayerManager pM, bool isAuto = false)
    {
        //cardStructure.Active(cardM.target, pM.pStructure);
        //GlobalEventManager.Instance.OnPlay();
        Property Card = cardStructure.property;
        if (!isAuto)
        {
            pM.PlayerMpManu(-cardStructure.property.Cost);
        }
        cardM.Hand.Remove(cardStructure);
        if (cardM.HandObject.Contains(cardStructure.obj))
        {
            //cardM.HandObject.Remove(cardStructure.obj);
        }
        else
        {
            //cardM.DeleteObjectIndex(cardStructure);
            //ActionQueueManager.Instance.EnqueueVoidAction(() => cardM.HandObject.Remove(cardStructure.obj));
        }
        //cardM.DeleteObjectIndex(cardStructure);
        //cardM.HandObject.Remove(cardStructure.obj);
    }
}

public class PlayToGrave : BasicPlay
{
    public override void Play(CardManager cardM, CardStructure cardStructure, PlayerManager pM, bool isAuto = false)
    {
        base.Play(cardM, cardStructure, pM);

        //cardStructure.Active(cardM.targetCell, pM.pStructure);
        //GlobalEventManager.Instance.OnPlay(cardStructure.property);

        Property Card = cardStructure.property;
        cardM.cardCell.CellOff(cardStructure, cardM.targetCell);
        cardStructure.Active(cardM.targetCell, pM.pStructure);
        GlobalEventManager.Instance.OnPlay(cardStructure.property);

        Card.SetCostOnlyTurn(false);


        if (cardStructure.isExtinction)
        {
            //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.DequeueCard(0.1f), 0.1f);
            ActionQueueManager.Instance.EnqueueEmpty(0f);
            cardM.GoToExtinction(cardStructure);
            ActionQueueManager.Instance.EnqueueEmpty(0.1f);
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.DequeueCard(0.2f), 0.1f);
        }
        else
        {
            bool wentToExtinction = false;
            if (cardStructure.property.cardElemental == ElementType.Fire) 
            {
                if (pM.pStructure.BuffManager.BuffNumber(Buff.WhenFirePlayExticntActive) > 0)
                {
                    ActionQueueManager.Instance.EnqueueEmpty(0f);
                    cardM.GoToExtinction(cardStructure);
                    ActionQueueManager.Instance.EnqueueEmpty(0.1f);
                    ActionQueueManager.Instance.EnqueueVoidActionAfter(() => cardM.DequeueCard(0.2f), 0.1f);
                    wentToExtinction = true;
                }
            }

            if (!wentToExtinction)
            {
                cardM.Graveyard.Add(Card);
                ActionQueueManager.Instance.EnqueueEmpty(0f);
                cardM.GoToGrave(cardStructure, 0f);
                ActionQueueManager.Instance.EnqueueEmpty(0.1f);
                ActionQueueManager.Instance.EnqueueVoidAction(() => cardM.DequeueCard(0.1f));
            }
        }

        //cardM.cardCell.CellOff(cardStructure, cardM.targetCell);
        //cardStructure.Active(cardM.targetCell, pM.pStructure);
        //GlobalEventManager.Instance.OnPlay(cardStructure.property);

        //Card.SetCostOnlyTurn(false);

    }
}


