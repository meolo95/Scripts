using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UILine : MonoBehaviour
{
    public RectTransform imageRectTransform;

    public Image image;

    public Sprite[] severalSprite;

    void Start()
    {
        //imageRectTransform = GetComponent<RectTransform>();
    }
    void Update()
    {
        
    }
    public void GetRandomLine()
    {
        Sprite newSprite = severalSprite[Utils.GetRandomIndex(0, severalSprite.Length)];
        image.sprite = newSprite;
    }

    public void Draw(Vector3 pointA, Vector3 pointB, float lineWidth)
    {
        GetRandomLine();

        Vector3 differenceVector = pointB - pointA;
        imageRectTransform.sizeDelta = new Vector2(differenceVector.magnitude, lineWidth);
        imageRectTransform.pivot = new Vector2(0, 0.5f);
        imageRectTransform.anchoredPosition = pointA;
        float angle = Mathf.Atan2(differenceVector.y, differenceVector.x) * Mathf.Rad2Deg;
        imageRectTransform.rotation = Quaternion.Euler(0, 0, angle);
        
    }

}
