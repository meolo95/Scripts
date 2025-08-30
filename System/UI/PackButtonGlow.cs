using PolyAndCode.UI.effect;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PackButtonGlow : UIGlow
{
    [SerializeField] CurrentPack currentPack;

    private void Awake()
    {
        uiGradient = gameObject.GetComponent<UIGradient>();
        alphaKeys = gradient.alphaKeys;
        colorKeys = gradient.colorKeys;

        //uIGradient.gradient = gradient;
        SetGradientAlpha(0f, 0f, 0f, new Vector2(0f, -0.5f));
    }

    private void Start()
    {
    }

    public override void SetTextOnOff()
    {
        if (LoadOutManager.Instance.enterM.currentPack == currentPack)
        {
            text.color = Color.white;
            IsOn = true;
            SetGradientAlpha(1f, 0f, 0.3f, new Vector2(0f, -0.5f));
            //Debug.Log("White");
        }
        else
        {
            text.color = Color.gray;
            IsOn = false;
            SetGradientAlpha(0f, 0f, 0.3f, new Vector2(0f, -0.5f));
            //Debug.Log("Gray");
        }
    }
}
