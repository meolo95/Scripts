using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UIPanel : MonoBehaviour
{
    public RectTransform rectTransform;
    public CanvasGroup canvas;
    public CanvasGroup backPanel;
    public DG.Tweening.Sequence mySequence;
    private void Awake()
    {
        
        //origin = rectTransform;
    }


    public virtual void Open(int x, int y, Vector2 origin)
    {
        Fade(backPanel, 0.9f, 0.5f);
        gameObject.SetActive(true);
        backPanel.gameObject.SetActive(true);
        mySequence = DOTween.Sequence();
        // Add the first animation
        mySequence.Append(rectTransform.DOAnchorPos(origin, 0.3f));

        // Add the second animation to start after the first one completes
        mySequence.Append(rectTransform.DOPunchAnchorPos(Vector2.right * x + Vector2.down * y, 0.5f, 2, 0, false));
        Fade(canvas, 1f, 0.5f);
    }



    public virtual void Close(float pos)
    {
        gameObject.SetActive(false);
        backPanel.gameObject.SetActive(false);
        rectTransform.DOAnchorPosX(pos, 0f);
        Fade(canvas, 0.1f, 0f);
        Fade(backPanel, 0f, 0.5f);
        //rectTransform.DOAnchorPos(origin.position, 0f);
    }

    public void AllClose()
    {
        Fade(backPanel, 0f, 0.5f);
    }

    public virtual void Fade(CanvasGroup canvas, float endValue, float duration = 0f)
    {
        canvas.DOFade(endValue, duration);
    }
}
