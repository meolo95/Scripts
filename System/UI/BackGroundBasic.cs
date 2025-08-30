using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BackGroundBasic : MonoBehaviour
{
    Material material;
    Sequence sequence;
    public CanvasGroup canvas;

    void Start()
    {
        Image image = GetComponent<Image>();
        image.material = Instantiate(image.material);
        material = image.materialForRendering;
    }

    void SetUp()
    {
        if (material == null)
        {
            Image image = GetComponent<Image>();
            image.material = Instantiate(image.material);
            material = image.materialForRendering;
        }
    }

    public void FadeUp(float width, bool check, float dotweenTime)
    {
        SetUp();
        if (check)
        {
            gameObject.SetActive(true);
        }
        sequence = DOTween.Sequence();
        sequence.Append(DOTween.To(() => material.GetFloat("_DirectionalAlphaFadeWidth"), x =>
        material.SetFloat("_DirectionalAlphaFadeWidth", x), width, dotweenTime));
        if (!check)
        {
            sequence.OnComplete(() => gameObject.SetActive(false));
        }
    }

    public virtual void Fade(CanvasGroup canvas, float endValue, float duration = 0f)
    {
        canvas.DOFade(endValue, duration);

    }

}
