using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuffHighlight : MonoBehaviour
{
    [SerializeField] RectTransform rect;
    Sequence sequence;
    public Image image;

    public void Activate()
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        sequence = DOTween.Sequence();
        sequence.Append(rect.DOScale(new Vector3(2f, 2f, 2f), 0f));
        sequence.Append(rect.DOScale(new Vector3(1f, 1f, 1f), 1.5f));

    }
}
