using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ObjectDotween : MonoBehaviour
{
    public float delay;
    public float time;
    public Transform trans;
    public Vector3 rot;

    public bool isPunch;
    public bool isRot;
    public bool isPos;
    


    private void OnEnable()
    {
        if (isPunch)
        {
            Punch();
        }

        if (isRot)
        {
            Rotation();
        }

        if (isPos)
        {
            Position();
        }
    }

    void Punch()
    {
        Sequence seqence = DOTween.Sequence();
        seqence.AppendInterval(delay);
        seqence.Append(trans.DOPunchRotation(rot, time));
    }

    void Rotation()
    {
        Sequence seqence = DOTween.Sequence();
        seqence.AppendInterval(delay);
        seqence.Append(trans.DOLocalRotate(rot, time, RotateMode.FastBeyond360).SetEase(Ease.Linear));
    }

    void Position()
    {
        Sequence seqence = DOTween.Sequence();
        seqence.AppendInterval(delay);
        seqence.Append(trans.DOLocalMove(rot, time).SetEase(Ease.Linear));
    }
}
