using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class OutlineHandle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public GameObject outline;
    bool IsOutlineOn;

    public void OnPointerEnter(PointerEventData eventData)
    {
        outline.SetActive(true);
        IsOutlineOn = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        outline.SetActive(false);
        IsOutlineOn = false;
    }

        public void OnDisable()
    {
        if (IsOutlineOn)
        {
            outline.SetActive(false);
            IsOutlineOn = false;
        }
    }
}
