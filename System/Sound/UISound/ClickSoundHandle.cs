using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickSoundHandle : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
{
    public string soundName;  // 재생할 사운드의 이름


    public string enterSoundName;
    public bool isEnterSound;
    public bool isClickSound = true;
    // IPointerClickHandler 인터페이스 구현
    public void OnPointerClick(PointerEventData eventData)
    {
        // 사운드 재생 코드
        if (isClickSound)
        {
            AudioManager.Instance.Play(soundName);
        }

        // 추가적으로 처리할 로직이 있으면 여기에 작성
        //Debug.Log("Mouse clicked on object: " + gameObject.name);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isEnterSound)
        {
            AudioManager.Instance.Play(enterSoundName);
        }
    }
}
