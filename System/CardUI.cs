using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;
public enum AddType { None, AddToHand, AddToDeck, AddToGrave }
public enum DeleteType { None, DeleteHand, DeleteDeck, DeleteGrave }

public enum ClickType { OnLoad, Remove, Change, Reinforce, Enlarge, None, Add, BattleAdd, HandleClick}

public interface UITouch
{
    public void PointEnter();
    public void PointExit();
}

public class CardUI : MonoBehaviour
{
    public Property property;

    public Image cardSprite;
    public Image blackSprite;


    public TextMeshProUGUI cost;
    public new TextMeshProUGUI name;
    public TextMeshProUGUI strings;
    public TextMeshProUGUI volumeText;
    public CardUIDescription CUdescription;

    public UIRendering render;

    public Image CardBackground;
    public Image TierJem;

    public CardSelect select;
    public CardSelectBattle battleSelect;
    public CardEscape escape;
    public CardLarge large;


    public UIBasic rectObject;
    

    public ClickType clickType;

    public bool Interectable = true;

    public void Awake()
    {
        render.Setting(gameObject);
    }

    public virtual void SetUp(Property property, bool check = true, bool isChecked = true)
    {
        render.Setting(gameObject);
        this.property = property;

        cardSprite.sprite = property.Sprite;
        blackSprite.sprite = property.Sprite;

        SetCost(property.Cost, property.IsCostChanged());
        name.text = LocalizationManager.GetLocalizedText(property.Name);

        if (!property.isPackable)
        {
            volumeText.text = "X";
        }
        else
        {
            volumeText.text = property.volume.ToString();
        }


        CardBackground.sprite = property.CardUIBackGround;
        TierJem.sprite = property.TierJem;

        if (property.enforce == 0)
        {
            //name.text = name.text;
        }
        else
        {
            name.text = LocalizationManager.GetLocalizedText(property.Name) + "+" + property.enforce.ToString();
        }
        CUdescription = new CardUIDescription(property.pairs, property.enforce, property.PrivateDescription, property);
        strings.text = CUdescription.FormatRemovedBrackets();

        //escape.SetUp();
        select.SetUp();


        //escape.Check = false;

        if (isChecked)
        {
            if (LoadOutManager.Instance.enterM.loadOut.CardList.Contains(property))
            {
                escape.Check = true;
            }
            else
            {
                escape.Check = false;
            }
        }
        else
        {
            escape.Check = false;
        }

            //render.FadeBack();

            //render.SetColor(false);

            render.SetTrueFalse(true);

        gameObject.SetActive(check);
    }


    public void SetTrueFalse(bool check)
    {
        render.SetTrueFalse(check);
    }

    public void SetSize(float input)
    {
        select.SetSize(input);
    }

    public void SetInteract(bool check)
    {
        render.SetRayCast(check);
    }


    public void SetCost(int input, int colored = 0)
    {

        cost.text = input.ToString();

        if (colored == 0)
        {
            cost.color = UnityEngine.Color.white;
        }
        else if (colored == 1)
        {
            cost.color = UnityEngine.Color.green;
        }
        else
        {
            cost.color = UnityEngine.Color.red;
        }
    }

    public void SetBlack(List<Property> loadOut)
    {
        if (loadOut.Contains(property))
        {
            escape.Check = true;
        }
        else
        {
            escape.Check = false;
        }
    }



    private void Update()
    {
        //render.SetColor(escape.Check);
    }

    bool IsTooltipOn;

    public void OnDisable()
    {
        if (IsTooltipOn)
        {
            ToolTipManager.Instance.HideAllTooltip();
            IsTooltipOn = false;
        }
    }

    public int deletePrice;

    public void AddSetUp(AddType add, DeleteType delete)
    {
        battleSelect.AddSetUp(add, delete);
    }



    //public ButtonOnClick cardButton;

    public void OnLoadCard()
    {
        escape.OnClick(property);
    }

    public void OnLargeCard()
    {
        large.OnClickEnlarge(property);
        //ToolTipManager.Instance.KeywordsCheck(CUdescription.Format());
    }

    public IClickHandler clickHandler;

    public void HandlerSetup(IClickHandler handler)
    {
        clickHandler = handler;
    }

    public void HandleClick()
    {
        escape.Check = clickHandler.HandleClick(property);
    }

    public void SelectToOriginDeck()
    {
        StageManager.Instance.AddOrigin(property);
        UIEffectManager.Instance.VFXPull("UITrail", render.rect.position, CameraOrt.Instance.ResolutionConverter(new Vector3(920f + 950f, 510f + 530f, 0f)), 1.5f);
        //render.CloseScale(0.5f);
        ToolTipManager.Instance.HideAllTooltip();
        StageManager.Instance.selector.SelectCard(this);
    }

    public void SelectPointEnter()
    {
        if (render.IsInter)
        {
            select.PointEnter();
        }
    }
    public void SelectPointExit()
    {
        if (render.IsInter)
        {
            select.PointExit();

        }
    }

    public void SellCard()
    {
        if (select.PointSelectSell(property))
        {
            UIEffectManager.Instance.VFXPull("CardSellExplosion", render.rect.position, 5f);
            gameObject.SetActive(false);
            ToolTipManager.Instance.HideAllTooltip();
        }
    }

    public void RemoveCard()
    {
        select.RemoveCard(property);
        ToolTipManager.Instance.HideAllTooltip();
    }

    public Property ChangeCard()
    {
        ToolTipManager.Instance.HideAllTooltip();
        return select.ChangeCard(property);
    }

    public void SelectOnBattle()
    {
        CardManager.Instance.SelectorOff();
        battleSelect.PointSelectBattle(property);
        //CardManager.Instance.SelectorOff();
    }

    public void PointEnterTooltip()
    {
        IsTooltipOn = true;
        SpriteTooltipOn();
        ToolTipManager.Instance.KeywordsCheck(CUdescription.Format(), gameObject.GetComponent<RectTransform>(), 0.35f, 0f);
        AudioManager.Instance.Play("CardUIOn");
    }
    public void PointExitTooltip()
    {
        IsTooltipOn = false;
        ToolTipManager.Instance.HideAllTooltip();
    }

    void SpriteTooltipOn()
    {
        if (property.targetActive != -1)
        {
            if (property.pairs[property.enforce].pairSet[property.targetActive].Key.activeTargets != null)
            {
                ToolTipManager.Instance.SpriteWordCheck(CUdescription.Format(), property.pairs[property.enforce].pairSet[property.targetActive].Key.activeTargets.xy);
            }
        }
    }


    public void Reinforce()
    {
        Property newpro = property;
        newpro.Reinforce(1);
        SetUp(newpro, false);
        
    }


    public void OnClick()
    {
        switch (clickType)
        {
            case ClickType.OnLoad:
                OnLoadCard(); break;

            case ClickType.Remove:
                ReinforceManager.Instance.SetupRemove(this.property, StageManager.Instance.selector.DeletePrice); break;

            case ClickType.Reinforce:
                ReinforceManager.Instance.SetupRein(this); break;

            case ClickType.Change:
                ReinforceManager.Instance.CardChange(this.property); break;

            case ClickType.None:
                break;

            case ClickType.Enlarge:
                OnLargeCard();
                break;

            case ClickType.Add:
                SelectToOriginDeck();
                PointExitTooltip();
                break;

            case ClickType.BattleAdd:
                SelectOnBattle();
                PointExitTooltip();
                break;

            case ClickType.HandleClick:
                HandleClick();
                break;
        }
    }

}


[System.Serializable]
public class UIRendering
{
    //public Image[] renders;
    public TextMeshProUGUI[] texts;
    Material newmaterial;
    public RectTransform rect;

    public CanvasGroup canvas;

    public bool IsInter = true;

    GameObject obj;

    public Image[] trueImages;
    public Image[] blackRenders;

    public void SetTrueFalse(bool check)
    {
        foreach (var render in trueImages)
        {
            render.gameObject.SetActive(check);
        }
        foreach (var render in blackRenders)
        {
            render.gameObject.SetActive(!check);
        }
    }


    public void SetRayCast(bool check)
    {
        canvas.interactable = check;
    }
    


    public void Setting(GameObject obj)
    {
        //Material mat = renders[0].material;
        //newmaterial = new Material(mat);

        this.obj = obj;

        //newmaterial = renders[0].material;
    }

    public void AddSetting()
    {
    }
    Sequence reinForcesequence;

    public void CardReinforce()
    {
        reinForcesequence = DOTween.Sequence();
        //OpenScale(0.5f);


        Vector3 pos = rect.position;
        Vector3 pos1 = pos + new Vector3(-100f, 50f, 0f);
        Vector3 pos2 = pos + new Vector3(50f, -100f, 0f);


        //reinForcesequence.AppendInterval(time);
        reinForcesequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("ReinforceEffectUI", pos, 5f));
        reinForcesequence.AppendInterval(0.3f);
        reinForcesequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("ReinforceEffectUI", pos1, 5f));
        reinForcesequence.AppendInterval(0.3f);
        reinForcesequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("ReinforceEffectUI", pos2, 5f));
    }

    public void CardRemove(float time)
    {
        UIEffectManager.Instance.VFXPull("DissolveEffectUI", rect.position, 5f);
    }

    public void CardChange()
    {
        UIEffectManager.Instance.VFXPull("ChangeEffectUI", rect.position, 5f);
    }

    public void Move(Vector2 pos, float time)
    {
        rect.DOMove(pos, time);
    }

    public void OpenScale(float time)
    {
        sequence = DOTween.Sequence();
        sequence.AppendCallback(() => obj.SetActive(true));
        sequence.Append(canvas.DOFade(1f, 0f));
        sequence.Append(rect.DOScale(new Vector3(0f, 0f, 1f), 0f));
        sequence.Append(rect.DOScale(new Vector3(1f, 1f, 1f), time));
    }

    public void CloseScale(float time)
    {
        sequence = DOTween.Sequence();
        sequence.Append(canvas.DOFade(0f, time));
        sequence.AppendCallback(() => obj.SetActive(false));
    }

    public void CloseScaleTrail(float time)
    {
        sequence = DOTween.Sequence();
        sequence.Append(canvas.DOFade(0f, time));
        sequence.AppendCallback(() => obj.SetActive(false));
    }

    Sequence sequence;


}