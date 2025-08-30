using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopAnimation : MonoBehaviour
{
    public float ScaleX;
    public float ScaleY;
    public float timeS;

    public float MoveX;
    public float MoveY;
    public float timeM;

    public float rot;
    public float timeR;

    Vector3 origin;

    private void Start()
    {
        origin = transform.position;

        Scale(ScaleX, ScaleY, timeS);

        Move(MoveX, MoveY, timeM);

        Rotation(rot, timeR);
    }

    public void Pause()
    {
        sequence.Pause();
        sequenceM.Pause();
        sequenceR.Pause();
    }
    public void Play()
    {
        sequence.Play();
        sequenceM.Play();
        sequenceR.Play();
    }

    Sequence sequence;
    Sequence sequenceM;
    Sequence sequenceR;

    public void Scale(float x, float y, float dotweenTime)
    {
        sequence = DOTween.Sequence();

        sequence.Append(transform.DOScale(new Vector3(x, y, 1), dotweenTime).SetEase(Ease.Linear));
        sequence.SetLoops(-1, LoopType.Yoyo);
    }
    public void Move(float x, float y, float dotweenTime)
    {
        sequenceM = DOTween.Sequence();

        sequenceM.Append(transform.DOMove(new Vector3(origin.x + x, origin.y + y, origin.z), dotweenTime).SetEase(Ease.Linear));
        sequenceM.SetLoops(-1, LoopType.Yoyo);

    }
    public void Rotation(float rot, float dotweenTime)
    {
        sequenceR = DOTween.Sequence();

        sequenceR.Append(transform.DORotate(new Vector3(0, 0, rot), dotweenTime).SetEase(Ease.Linear));
        sequenceR.SetLoops(-1, LoopType.Yoyo);
    }
}
