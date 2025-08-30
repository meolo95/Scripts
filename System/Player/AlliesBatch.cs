using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AlliesBatch : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Structure structure;

    public Slider hpBar;

    public RectTransform rect;
    public RectTransform basicRect;

    public GameObject portraitObject;

    public Image backGround;
    public Image baseCharacter;
    public Image front;
    public Image parts;

    bool isSetted;

    public CanvasGroup canvas;

    public void MoveNow()
    {
        SetInteractable(true);
        //rect.DOMove(basicRect.position, 0f);
        //rect.localPosition = new Vector2(0f, 0f);
        rect.DOKill();
        rect.DOAnchorPos(Vector2.zero, 0f);
    }

    public void MoveTo(Vector2 pos)
    {
        rect.DOMove(pos, 0f);
    }
    
    public void Setup()
    {
        gameObject.SetActive(true);
        portraitObject.SetActive(false);
        isSetted = false;
    }


    public void PortraitSet(Portrait portrait)
    {
        if (portrait.background != null)
        {
            backGround.gameObject.SetActive(true);
            backGround.sprite = portrait.background;
        }
        else
        {
            backGround.gameObject.SetActive(false);
        }

        if (portrait.background != null)
        {
            backGround.gameObject.SetActive(true);
            backGround.sprite = portrait.background;
        }
        else
        {
            backGround.gameObject.SetActive(false);
        }

        if (portrait.baseCharacter != null)
        {
            baseCharacter.gameObject.SetActive(true);
            baseCharacter.sprite = portrait.baseCharacter;
        }
        else
        {
            baseCharacter.gameObject.SetActive(false);
        }

        if (portrait.front != null)
        {
            front.gameObject.SetActive(true);
            front.sprite = portrait.front;
        }
        else
        {
            front.gameObject.SetActive(false);
        }

        if (portrait.parts != null)
        {
            parts.gameObject.SetActive(true);
            parts.sprite = portrait.parts;
        }
        else
        {
            parts.gameObject.SetActive(false);
        }


        portraitObject.SetActive(true);
    }

    public void SetStructure(Structure structure)
    {
        this.structure = structure;
        isSetted = true;
    }

    public void Used()
    {
        MoveNow();
        gameObject.SetActive(false);
        
    }

    public void SetInteractable(bool check)
    {
        //canvas.interactable = check;
        //canvas.blocksRaycasts = check;
    }


    public void Enter()
    {
        BatchManager.Instance.BatchMouseEnter(this);
    }
    public void Exit()
    {
        BatchManager.Instance.BatchMouseExit(this);
    }
    public void Down()
    {
        if (isSetted)
        {
            BatchManager.Instance.BatchMouseDown(this);
            SetInteractable(false);
            AudioManager.Instance.Play("BatchClick");
        }
    }
    public void Up()
    {
        if (isSetted)
        {
            BatchManager.Instance.BatchMouseUp(this);
            SetInteractable(true);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Down();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Up();
        }
    }


}
