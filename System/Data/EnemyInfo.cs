using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public interface Clicker
{
    public void Click();
}


public class EnemyInfo : MonoBehaviour
{
    public EnemyProperty enemy;
    public Image image;
    public Image backGround;
    public Image front;
    public Image parts;
    [SerializeField] public TextMeshProUGUI volume;

    //public UIRendering render;

    public bool isUsing;

    public virtual void SetUp(EnemyProperty enemy)
    {
        this.enemy = enemy;

        if (enemy == null)
        {
            gameObject.SetActive(true);
            return;
        }

        if (enemy.portrait.front != null )
        {
            front.gameObject.SetActive(true);
            front.sprite = enemy.portrait.front;
        }
        else
        {
            front.gameObject.SetActive( false );
        }


        if (enemy.portrait.parts != null)
        {
            parts.gameObject.SetActive(true);
            parts.sprite = enemy.portrait.parts;
        }
        else
        {
            parts.gameObject.SetActive(false);
        }

        if (enemy.portrait.baseCharacter != null)
        {
            image.gameObject.SetActive(true);
            image.sprite = enemy.portrait.baseCharacter;
        }
        else
        {
            image.gameObject.SetActive(false);
        }

        if (enemy.portrait.background != null)
        {
            backGround.gameObject.SetActive(true);
            backGround.sprite = enemy.portrait.background;
        }
        else
        {
            backGround.gameObject.SetActive(false);
        }



        if (!enemy.isCatchable)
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
                volume.text = enemy.volume.ToString();
            }
        }
        //render.Setting(gameObject);

        SetRelic(null);

        gameObject.SetActive(true);
    }

    public virtual void SetOff()
    {
        front.gameObject.SetActive(false);
        parts.gameObject.SetActive(false);
        image.gameObject.SetActive(false);
        backGround.gameObject.SetActive(false);

        enemy = null;

        if (volume != null)
        {
            volume.text = "";
        }

        isUsing = false;
    }
    public virtual void SetOffOnly()
    {
        front.gameObject.SetActive(false);
        parts.gameObject.SetActive(false);
        image.gameObject.SetActive(false);
        backGround.gameObject.SetActive(false);

        enemy = null;
        if (volume != null)
        {
            volume.text = "";
        }

        isUsing = false;
    }


    public void HandlerSetup(IClickHandler handler)
    {
        clickHandler = handler;
    }

    public IClickHandler clickHandler;

    public virtual void Click()
    {
        clickHandler.HandleClick(enemy);
    }
    
    public void ButtonActivate()
    {
        Button button = GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(Click);
    }

    public virtual void SetBlack(List<EnemyProperty> BlackList)
    {

    }


    public Image relicImage;
    public GameObject relicFrame;
    public Relics relic;
    public void SetRelic(Relics relic)
    {
        

        if (relicImage != null)
        {
            if (relic == null)
            {
                if (relicFrame != null)
                {
                    relicFrame.SetActive(false);
                }
                this.relic = null;
                relicImage.gameObject.SetActive(false);
                return;
            }

            this.relic = relic;
            relicFrame.SetActive(true);
            relicImage.gameObject.SetActive(true);
            relicImage.sprite = relic.sprite;
        }
    }


    protected bool IsTooltipOn;
    public void OnDisable()
    {
        if (IsTooltipOn)
        {
            ToolTipManager.Instance.HideAllTooltip();
            IsTooltipOn = false;
        }
    }

    public virtual void PointEnterTooltip()
    {
        if (enemy == null)
        {
            return;
        }


        IsTooltipOn = true;
        //ToolTipManager.Instance.KeywordsCheck(buffNames, gameObject.GetComponent<RectTransform>());

        ToolTipManager.Instance.ShowTooltipRect(ReturnToolTips(), gameObject.GetComponent<RectTransform>().position, 0f, 0f, false);

        AudioManager.Instance.Play("CardUIOn");
    }
    public virtual void PointExitTooltip()
    {
        if (enemy == null)
        {
            return;
        }

        IsTooltipOn = false;
        ToolTipManager.Instance.HideAllTooltip();
    }
    public virtual List<TooltipContent> ReturnToolTips()
    {
        List<TooltipContent> contents = new List<TooltipContent>();

        TooltipContent tempContent = new TooltipContent();

        tempContent.header = enemy.Name;
        tempContent.content = LocalizationManager.GetLocalizedText(enemy.description);

        contents.Add(tempContent);

        if (relic != null)
        {
            contents.AddRange(relic.tooltip());
        }

        return contents;
    }
}
