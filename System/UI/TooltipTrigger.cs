using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("enter");
        //ToolTipManager.ShowTooltip();
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("exit");
        //ToolTipManager.HideTooltip();
    }

}
