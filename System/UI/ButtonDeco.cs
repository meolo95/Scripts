using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonDeco : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public GameObject selectedMark;

    public GameObject onMark;

    public bool isOn;

    public bool isOnMarked = true;

    bool isSel;

    //public bool isOnMarked;

    public string selectSound;
    public bool selSound;

    public bool unselSound;
    public string unselectSound;

    public bool isSelected
    {
        get
        {
            return isSel;
        }
        set
        {

            isSel = value;

            if (selSound)
            {
                if (isSel == true)
                {
                    AudioManager.Instance.Play(selectSound);
                }

            }

            if (unselSound)
            {
                if (!isSel)
                {
                    AudioManager.Instance.Play(unselectSound);
                }
            }
        }
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        MouseOn(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        MouseOn(false);
    }

    private void OnDisable()
    {
        MouseOn(false);
    }


    void Update()
    {
        Selected(isSelected);
    }

    public void MouseOn(bool check)
    {
        if (isOnMarked)
        {
            onMark.SetActive(check);
        }
    }

    public void Selected(bool check)
    {
        if (selectedMark != null)
        {
            selectedMark.SetActive(check);
        }
    }

    public void SetSelected(bool check)
    {
        isSelected = check;
        Selected(isSelected);
    }
}
