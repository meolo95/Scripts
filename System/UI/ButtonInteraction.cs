using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonInteraction : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public DG.Tweening.Sequence mySequence;
    public bool IsOn;
    public RectTransform rectTransform;
    Vector3 scale;
    Vector3 pos;
    Quaternion rot;

    //Image image;

    public float bigNumberX = 1f;
    public float bigNumberY = 1f;
    private void Awake()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }
        //image = GetComponent<Image>();
        pos = rectTransform.anchoredPosition;
        rot = rectTransform.rotation;
        scale = rectTransform.localScale;
    }

    public void OnDisable()
    {
        DoScaleOrigin(0f);
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        DoBig(bigNumberX, bigNumberY, 0f);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        DoScaleOrigin(0.1f);
    }




    public void DoBig(float x, float y, float time)
    {
        mySequence.Kill();
        mySequence = DOTween.Sequence();
        mySequence.Append(rectTransform.DOScale(new Vector3(scale.x * x, scale.y * y, scale.z), time));
    }
    public void DoSmall(float x, float y, float time)
    {
        rectTransform.DOScale(new Vector3(scale.x - x, scale.y - y, scale.z), time);
    }

    public void DoScaleOrigin(float time)
    {
        mySequence.Kill();
        mySequence = DOTween.Sequence();
        mySequence.Append(rectTransform.DOScale(scale, time));
    }

    public void Do()
    {

    }
}
