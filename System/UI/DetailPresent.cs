using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DetailPresent
{
    public RectTransform MapMask;

    Sequence sequence;

    public void SequenceActivate(float time)
    {
        sequence = DOTween.Sequence();

        sequence.AppendInterval(time);
        sequence.AppendCallback(() => NodeMaskingOff());
    }




    public void NodeMaskingOff()
    {
        MapMask.DOScale(new Vector3(1500f, 1200f, 1f), 1f);
    }
}
