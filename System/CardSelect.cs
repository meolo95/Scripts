using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;





[System.Serializable]
public class CardSelect : UITouch
{
    Trs origin;
    Trs SelectTrs;

    Vector3 originscl = new Vector3(0f, 0f, 0f);
    private Vector3 initialScale;

    public RectTransform rectTransform;

    
    public void SetSize(float input)
    {
        if (initialScale == Vector3.zero)
        {
            InitScale(); // 안전하게 보장
        }

        originscl = initialScale * input;
        rectTransform.localScale = originscl;

        SetUp();
    }

    public void InitScale()
    {
        if (initialScale == Vector3.zero)
        {
            initialScale = rectTransform.localScale;
            originscl = initialScale; // 최초에는 동일
        }
    }

    public void SetUp()
    {
        InitScale();

        origin = new Trs(rectTransform.anchoredPosition, rectTransform.localScale, Quaternion.identity);
        SelectTrs = new Trs(rectTransform.anchoredPosition, origin.scl * 1.2f, Quaternion.identity);
        rectTransform.DOScale(originscl, 0);
    }


    public void PointEnter()
    {
        rectTransform.DOScale(originscl * 1.2f, 0.2f);
    }
    public void PointExit()
    {
        rectTransform.DOScale(originscl, 0.2f);
    }
    public bool PointSelectAdd(Property property)
    {
        return StageManager.Instance.selector.BuyCard(property);

    }

    public bool PointSelectSell(Property property)
    {
        if (StageManager.Instance.selector.SellCard(property))
        {
            return true;
        }
        else
        {
            return false;
        }

    }

    public void RemoveCard(Property property)
    {
        StageManager.Instance.selector.RemoveCard(property);
    }
    
    public Property ChangeCard(Property property)
    {
        return StageManager.Instance.selector.ChangeCard(property);
    }
    
}
