using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MapControl : MonoBehaviour
{
    public RectTransform rectTransform;
    Vector2 origin;
    public DG.Tweening.Sequence mySequence;
    public SpriteRenderer background;

    public void SetUp()
    {
        origin = rectTransform.anchoredPosition;
    }

    public void Open(float posX, float posY, float time)
    {
        mySequence = DOTween.Sequence();
        //background.gameObject.SetActive(true);
        //background.color 
        mySequence.Append(rectTransform.DOAnchorPos(new Vector2(origin.x + posX, origin.y + posY), 0f));
        mySequence.Append(rectTransform.DOAnchorPos(origin, time));
    }

    public void Close(float posX, float posY, float time)
    {
        mySequence = DOTween.Sequence();
        //background.gameObject.SetActive(true);
        //background.color 
        mySequence.Append(rectTransform.DOAnchorPos(origin, 0f));
        mySequence.Append(rectTransform.DOAnchorPos(new Vector2(origin.x + posX, origin.y + posY), time));
        //background.gameObject.SetActive(false);
    }
}
