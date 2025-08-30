using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class RelicsInfo : MonoBehaviour
{
    public Relics relics;
    public Image image;
    public Image tierGem;
    [SerializeField] TextMeshProUGUI volume;


    public void Awake()
    {
        //render.Setting(gameObject);
    }

    public virtual void SetUp(Relics relics)
    {
        this.relics = relics;
        image.sprite = relics.sprite;

        if (!relics.isPackable)
        {
            if (volume != null)
            {
                volume.text = "X";
            }
        }
        else
        {
            if (volume != null)
            {
                volume.text = relics.volume.ToString();
            }
        }

        SetTierGem(relics.Tier);

        gameObject.SetActive(true);
    }

    public bool isDescription = true;

    public void PointEnterTooltip()
    {
        if (relics != null)
        {
            if (isDescription)
            {
                ToolTipManager.Instance.ShowTooltipRect(relics.tooltip(), gameObject.GetComponent<RectTransform>().position, 0.2f, 0f, false);
            }
            else
            {
                List<TooltipContent> list = new List<TooltipContent>();
                ToolTipManager.Instance.ShowTooltipRect(list, gameObject.GetComponent<RectTransform>().position, 0.2f, 0f, false);
            }

                // 툴팁 키워드 분석 추가
                string desc = relics.GetTooltipDescription(); // → RUDescription.FormatDescription(this) 결과
            ToolTipManager.Instance.KeywordsCheckAppend(desc);

            //ToolTipManager.Instance.ShowTooltipRect(relics.tooltip(), gameObject.GetComponent<RectTransform>().position, 0, 0, false);
        }

        //AudioManager.Instance.Play("CardUIOn");
    }
    public void PointExitTooltip()
    {
        if (relics != null)
        {
            ToolTipManager.Instance.HideAllTooltip();
        }
    }

    public virtual void DeActivate()
    {
        if (volume != null)
        {
            volume.text = "";
        }
        
    }

    public void SetOff()
    {
        tierGem.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }

    public void HandlerSetup(IClickHandler handler)
    {
        clickHandler = handler;
    }

    public IClickHandler clickHandler;

    public virtual void Click()
    {
        clickHandler.HandleClick(relics);
    }

    public virtual void SetBlack(List<Relics> BalckList)
    {
    }

    public Sprite[] gems;
    public void SetTierGem(int tier)
    {
        if (gems == null)
        {
            return;
        }
        if (tierGem != null)
        {
            tierGem.gameObject.SetActive(true);
            tierGem.sprite = gems[tier - 1];
        }
    }
}
