using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipMaker : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string description;
    public RectTransform rect;

    public float x;
    public float y;

    public float pivotX;
    public float pivotY;

    bool IsTooltipOn;

    bool IsUsable;

    public void Setup(string description)
    {
        this.description = description;

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ToolTipOn();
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




    public void ToolTipOn()
    {
        List<TooltipContent> tooltip = new List<TooltipContent>();
        List<Property> Properties = new List<Property>();


        Vector3 pos = rect.position;
        pos.x += x;
        pos.y += y;


        ToolTipManager.Instance.ShowTooltipRect(tooltip, pos, pivotX, pivotY);
        ToolTipManager.Instance.ShowTooltipCard(Properties);
        IsTooltipOn = true;
    }
}
