using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using static UnityEngine.RuleTile.TilingRuleOutput;

[System.Serializable]
public class EventEffecter
{
    public UIBasic eventShaker;
    public GameObject shaker;
    public RectTransform rect;

    public ScreenEffect screenEffect;

    Sequence sequence;
    public void Shake(float duration, float magnitude, float delay = 0f)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }

        sequence = DOTween.Sequence();
        int vibrato = Mathf.CeilToInt(duration * 100);
        sequence.AppendInterval(delay);
        sequence.Append(rect.DOShakeAnchorPos(duration, new Vector3(magnitude, magnitude, 0), vibrato, 90, false, true)).SetUpdate(false);
    }

    

    Sequence reinSequence;
    public void ReinforceShake()
    {
        if (reinSequence != null)
        {
            if (reinSequence.IsPlaying())
            {
                //reinSequence.Kill();
                return;
            }
        }

        reinSequence = DOTween.Sequence();

        reinSequence.AppendCallback(() => Shake(0.2f, 35f, 0f));
        reinSequence.AppendCallback(() => AudioManager.Instance.Play("CardReinforce"));
        reinSequence.AppendInterval(0.4f);
        reinSequence.AppendCallback(() => Shake(0.2f, 35f, 0f));
        reinSequence.AppendCallback(() => AudioManager.Instance.Play("CardReinforce"));
        reinSequence.AppendInterval(0.4f);
        reinSequence.AppendCallback(() => Shake(0.2f, 35f, 0f));
        reinSequence.AppendCallback(() => AudioManager.Instance.Play("CardReinforce"));
        reinSequence.AppendInterval(0.4f);


    }
}
