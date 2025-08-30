using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Windows;
using UnityEngine.UI;
using DG.Tweening;

public class BuffUI : MonoBehaviour
{
    [SerializeField] BuffSprite sprites;
    [SerializeField] Sprite sprite;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Image image;
    [SerializeField] TextMeshPro text;

    [SerializeField] HighlightText BuffText;

    [SerializeField] BuffHighlight BuffScaleEffect;

    [SerializeField] CanvasGroup canvas;

    public Buff buff;

    public void Highlight()
    {
        BuffScaleEffect.Activate();
    }


    Sequence sequence;
    public void SetAlpha(bool check)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }

        sequence = DOTween.Sequence();

        if (check)
        {
            sequence.Append(canvas.DOFade(1f, 0.2f));
        }
        else
        {
            sequence.Append(canvas.DOFade(0.05f, 0.2f));
        }
        

    }

    public void SetUp(Buff buff)
    {
        this.buff = buff;
        gameObject.SetActive(true);

    }


    public void UISetUp(int input)
    {
        if (input == 0)
        {
            DeActive();
        }
        else
        {
            gameObject.SetActive(true);
            //SetAlpha(false);
            image.sprite = BuffListManager.Instance.BuffSprite(buff);
            BuffScaleEffect.image.sprite = image.sprite;
            //text.text = input.ToString();
            BuffText.SetText(input.ToString());
        }
       
    }
    


    public void DeActive()
    {
        image.sprite = null;
        BuffText.SetText("");
        gameObject.SetActive(false);
        //SetAlpha(false);
    }
}


