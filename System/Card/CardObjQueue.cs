using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CardObjQueue
{
    Queue<CardStructure> objQueue = new Queue<CardStructure>();
    List<Trs> posQueue = new List<Trs>();

    public void Setup()
    {
        for (int i = 0; i < 6; i++)
        {
            //Trs trs = new Trs(new Vector3(-7f - i * 1f, 0f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity);
            //posQueue.Add(trs);
            if (i == 0)
            {
                //Trs trs = new Trs(new Vector3(0f, 0f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity);
                //posQueue.Add(trs);
            }
            else
            {
                //Trs trs = new Trs(new Vector3(-7f + i * 2f, 0f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity);
                //posQueue.Add(trs);
            }
        }
        posQueue.Add(new Trs(new Vector3(-7f, 0f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity));
        posQueue.Add(new Trs(new Vector3(-6.8f, 1.2f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity));
        posQueue.Add(new Trs(new Vector3(-5.6f, -2.3f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity));
        posQueue.Add(new Trs(new Vector3(-4.5f, 2.1f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity));
        posQueue.Add(new Trs(new Vector3(-3.4f, -1.6f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity));
        posQueue.Add(new Trs(new Vector3(-2.7f, 0.9f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity));
        posQueue.Add(new Trs(new Vector3(-1.9f, -2.0f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity));
    }

    public void Enqueue(CardStructure card, float time)
    {
        objQueue.Enqueue(card);
        AssignCardPosition(card);
        ActionQueueManager.Instance.EnqueueVoidAction(() => Move(time));
        Move(time);
    }

    


    private List<int> availablePosIndices = new List<int> { 1, 2, 3, 4, 5 };
    private Dictionary<CardStructure, int> cardToPosMap = new Dictionary<CardStructure, int>();

    private void AssignCardPosition(CardStructure card)
    {
        if (cardToPosMap.ContainsKey(card))
            return;

        if (objQueue.Count == 1)
        {
            cardToPosMap[card] = 0; // 첫 번째 카드 → posQueue[0]
        }
        else if (availablePosIndices.Count > 0)
        {
            int randIndex = Random.Range(0, availablePosIndices.Count);
            int posIndex = availablePosIndices[randIndex];
            availablePosIndices.RemoveAt(randIndex);
            cardToPosMap[card] = posIndex;
        }
        else
        {
            cardToPosMap[card] = -1; // fallback
        }
    }
    private void ReleaseCardPosition(CardStructure card)
    {
        if (!cardToPosMap.ContainsKey(card))
            return;

        int posIndex = cardToPosMap[card];
        if (posIndex >= 1 && posIndex <= 5)
        {
            availablePosIndices.Add(posIndex);
        }

        cardToPosMap.Remove(card);
    }
    private void MoveCardToAssignedPosition(CardStructure card, float time)
    {
        if (!cardToPosMap.TryGetValue(card, out int posIndex) || posIndex < 0 || posIndex >= posQueue.Count)
        {
            Trs fallback = new Trs(
                Utils.RandomPos(new Vector3(-4.5f, 0f, 0f), 3f, 2.5f),
                new Vector3(1.5f, 1.5f, 5f),
                Quaternion.identity
            );
            card.obj.move.BasicMove(fallback, time);
            return;
        }

        card.obj.move.BasicMove(posQueue[posIndex], time);
    }


    public void Move(float time)
    {
        for (int i = 0; i < objQueue.Count; i++)
        {
            CardStructure card = objQueue.ElementAt(i);
            card.gameObject.GetComponent<CardOrder>().SetRender((i + 1) * -20);

            if (!card.obj.QueueCehck()) continue;

            //Debug.Log($"[QueueMove] i={i}, card={card.property.Name}, obj={card.obj.name}, QueueCehck={card.obj.QueueCehck()}");

            card.obj.SetQueueable(false);
            MoveCardToAssignedPosition(card, time);
        }
    }

    public void Dequeue(float time)
    {
        if (objQueue.Count != 0)
        {
            CardStructure removed = objQueue.Dequeue();
            ReleaseCardPosition(removed);
        }


        ActionQueueManager.Instance.EnqueueVoidAction(() => Move(time));
        Move(time);
    }
}
