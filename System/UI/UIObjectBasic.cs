using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIObjectBasic : MonoBehaviour
{
    public Transform trs;
    public DG.Tweening.Sequence mySequence;
    Vector2 origin;

    public bool IsOn = false;

    bool Setted;
    private void Awake()
    {
        Vector2 temp = trs.position;
        origin = temp;
        Setted = true;
    }

    public void SetUp()
    {
        if (!Setted)
        {
            Vector2 temp = trs.position;
            origin = temp;
            Setted = true;
        }
    }

    public virtual void Open(float posX, float posY, float time, Ease ease = Ease.OutCirc)
    {
        SetUp();
        if (!IsOn)
        {
            if (mySequence != null)
            {
                if (mySequence.IsPlaying())
                {
                    mySequence.Kill();
                }
            }
            mySequence = DOTween.Sequence();
            IsOn = true;

            mySequence.Append(trs.DOMove(new Vector2(origin.x + posX, origin.y + posY), 0f));
            mySequence.Append(trs.DOMove(origin, time).SetEase(ease));
        }
    }


    public virtual void Move(float posX, float posY, float time)
    {
        if (mySequence != null)
        {
            if (mySequence.IsPlaying())
            {
                mySequence.Kill();
            }
        }
        //origin = rectTransform;
        mySequence = DOTween.Sequence();
        mySequence.Append(trs.DOMove(new Vector2(posX, posY), time));
    }


    public virtual void Close(float time)
    {
        if (IsOn)
        {
            IsOn = false;
            gameObject.SetActive(false);
        }
    }

    public virtual void Close(float posX, float posY, float time)
    {
        SetUp();
        if (IsOn)
        {
            if (mySequence != null)
            {
                if (mySequence.IsPlaying())
                {
                    mySequence.Kill();
                }
            }
            IsOn = false;
            mySequence = DOTween.Sequence();
            mySequence.Append(trs.DOMove(origin, 0f));
            mySequence.Append(trs.DOMove(new Vector2(origin.x + posX, origin.y + posY), time));
        }

    }

    public bool CheckOpenClose(float posX, float posY, float time, Ease ease = Ease.OutCirc)
    {
        SetUp();
        if (IsOn)
        {
            Close(posX, posY, time);
            return false;
        }
        else
        {
            Open(posX, posY, time, ease);
            return true;
        }
    }

}
