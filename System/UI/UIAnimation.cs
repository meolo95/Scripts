using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UIAnimation : UIBasic
{

    public Vector3 scalaFactor;
    public Vector3 posFactor;

    public DG.Tweening.Sequence addSequence;

    public bool scaleAnim = true;
    public bool posAnim;

    public bool isRestarted;

    public float beforeTime = 0f;
    public float animTime = 0.8f;
    public float afterTime = 0f;

    private void Awake()
    {
        Vector2 temp = rectTransform.anchoredPosition;
        origin = temp;
    }

    public void OnEnable()
    {
        if (scaleAnim)
        {
            AnimateRot();
        }

        if (posAnim)
        {
            AnimatePos(isRestarted ? LoopType.Restart : LoopType.Yoyo);
        }

    }

    public void SetActive(bool check)
    {
        gameObject.SetActive(check);
    }

    public void AnimateRot()
    {
        if (addSequence != null)
        {
            if (addSequence.IsPlaying())
            {
                addSequence.Kill();
                
            }
        }

        addSequence = DOTween.Sequence();

        addSequence.Append(rectTransform.DOScale(new Vector3(1f, 1f, 1f), 0f));

        addSequence.Append(rectTransform.DOScale(new Vector2(scalaFactor.x, scalaFactor.y), animTime));

        addSequence.SetLoops(-1, LoopType.Yoyo);
    }

    public void AnimatePos(LoopType lType = LoopType.Yoyo)
    {
        if (addSequence != null)
        {
            if (addSequence.IsPlaying())
            {
                addSequence.Kill();

            }
        }

        addSequence = DOTween.Sequence();

        addSequence.AppendInterval(beforeTime);
        addSequence.Append(rectTransform.DOAnchorPos(new Vector2(origin.x + posFactor.x, origin.y + posFactor.y), animTime));
        addSequence.AppendInterval(afterTime);

        addSequence.SetLoops(-1, lType);
    }

}
