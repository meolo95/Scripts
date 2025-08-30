using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardObject : MonoBehaviour
{
    public Trs originTrs;
    public Move move;
    public BoxCollider2D boxCollider;

    bool isQueueable;

    bool isMoved;

    public void SetUp(bool isEnqueue)
    {
        move = new Move(gameObject.transform);
        if (isEnqueue )
        {
            SetQueueable(true);
        }
        else
        {
            ActionQueueManager.Instance.EnqueueVoidAction(() => SetQueueable(true));
        }
    }

    public bool QueueCehck()
    {
        return isQueueable;
    }


    public void SetQueueable(bool check)
    {
        isQueueable = check;
    }

    public void SetEnable(bool check)
    {
        boxCollider.enabled = check;
    }
}
