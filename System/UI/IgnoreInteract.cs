using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class IgnoreInteract : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        // 마우스 버튼을 눌렀을 때 아무 동작도 하지 않고 무시합니다.
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // 마우스 버튼을 뗄 때 아무 동작도 하지 않고 무시합니다.
    }

}
