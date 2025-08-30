using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HighlightText : MonoBehaviour
{

    public TextMeshPro TMP;
    Vector3 originalScale = new Vector3(1f, 1f, 1f);
    private void Awake()
    {
        originalScale = new Vector3(1f, 1f, 1f);
    }

    public void SetText(string text)
    {
        if (TMP.text == text)
        {

        }
        else
        {
            TMP.text = text;
            TextHighLight();
        }
    }

    public void TextHighLight()
    {
        // 확대할 텍스트 크기 (2배 확대)
        Vector3 enlargedScale = originalScale * 6f;
        Sequence sequence = DOTween.Sequence();

        // 확대 애니메이션
        sequence.Append(TMP.transform.DOScale(enlargedScale, 0f)); // 0초에 즉시 확대
        // 원래 크기로 돌아오는 애니메이션
        sequence.Append(TMP.transform.DOScale(originalScale, 0.5f).SetEase(Ease.OutQuad)); // `duration` 동안 원래 크기로 돌아오게 설정

        // Ensure that the animation plays correctly
        sequence.Play();
    }
}
