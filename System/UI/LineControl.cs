using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineControl : MonoBehaviour
{
    public RectTransform p1;
    public RectTransform p2;
    public UILine ui;

    private void Awake()
    {
        ui.Draw(p1.anchoredPosition, p2.anchoredPosition, 40.0f);
    }
}
