using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TooltipTriggerS : MonoBehaviour
{
    private void OnMouseEnter()
    {
        Debug.Log("enter");
        //ToolTipManager.ShowTooltip();
    }
    private void OnMouseExit()
    {
        Debug.Log("exit");
        //ToolTipManager.HideTooltip();
    }
}
