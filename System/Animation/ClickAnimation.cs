using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickAnimation : MonoBehaviour
{

    Vector3 origin;
    public LoopAnimation loop;

    private void Start()
    {
        origin = transform.position;
    }


    Sequence AnimSequence;


    public Vector3 scale;
    public Vector3 position;
    public float rotate;
    public float AnimTime;

    public void Animation()
    {
        if (AnimSequence != null)
        {
            if (AnimSequence.IsPlaying())
            {
                AnimSequence.Goto(AnimSequence.Duration(), true);
            }
        }

        AnimSequence = DOTween.Sequence();
        AnimSequence.AppendCallback(() => loop.Pause());
        AnimSequence.Append(transform.DOPunchPosition(position, AnimTime, 6));
        AnimSequence.Join(transform.DOPunchRotation(new Vector3(0, 0, rotate), AnimTime, 6));
        AnimSequence.AppendCallback(() => loop.Play());
    }

    public void Anima2tion()
    {
        if (AnimSequence != null)
        {

        }

        AnimSequence = DOTween.Sequence();
        AnimSequence.Append(transform.DOScale(scale, AnimTime).SetEase(Ease.Unset));
        AnimSequence.Join(transform.DOMove(origin + position, AnimTime).SetEase(Ease.Unset));
        AnimSequence.Join(transform.DORotate(new Vector3(0, 0, rotate), AnimTime).SetEase(Ease.Unset));
        AnimSequence.SetLoops(2, LoopType.Yoyo);
    }
}
