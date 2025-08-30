using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIToolTipHandle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string Keyword;
    public RectTransform rect;

    public float x;
    public float y;

    bool IsTooltipOn;

    public bool isUsingKeyword = true;

    public void OnPointerEnter(PointerEventData eventData)
    {
        ToolTipOn();
        IsTooltipOn = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ToolTipManager.Instance.HideAllTooltip();
        IsTooltipOn = false;
    }

    public void OnDisable()
    {
        if (IsTooltipOn)
        {
            ToolTipManager.Instance.HideAllTooltip();
            IsTooltipOn = false;
        }
    }


    public List<TooltipContent> AdditionalTooltip = new List<TooltipContent>();

    public void SetAddTooltip(TooltipContent tooltip)
    {
        AdditionalTooltip.Clear();
        AdditionalTooltip.Add(tooltip);
    }


    public void ToolTipOn()
    {
        List<TooltipContent> tooltip = new List<TooltipContent>();
        
        if (isUsingKeyword)
        {
            tooltip.Add(ToolTipManager.Instance.UIKeywords.KeywordToolTip(Keyword));
        }

        foreach (TooltipContent tooltipContent in AdditionalTooltip)
        {
            tooltip.Add(tooltipContent);
        }

        Vector3 pos = rect.position;
        pos.x += x;
        pos.y += y;


        ToolTipManager.Instance.ShowTooltipRect(tooltip, pos, 0.15f, 0.1f, false);
    }
}
