using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using TMPro;


public class TarkovInventory : MonoBehaviour, IClickHandler
{
    //public UIBasic background;
    public UIBasic relicInven;
    public UIBasic cardInven;
    public UIBasic enemyInven;
    public UIBasic back;
    public UIBasic desc;


    public ShowCards cards;



    public EnemyEscape[] enemies;

    public ShowRelics showRelics;

    public LoadOut loadOut;

    public TextMeshProUGUI maxV;
    public TextMeshProUGUI currentV;

    public UIToolTipHandle volumeTooltipHandle;


    Sequence sequence;
    public void PanelAnimation()
    {
        sequence = DOTween.Sequence();

        //sequence.AppendCallback(() => background.Open(0f, 0f, 0.7f));
        sequence.AppendInterval(1.5f);
        sequence.AppendCallback(() => relicInven.Open(0f, -300f, 0.5f));
        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() => enemyInven.Open(-300f, 0f, 0.5f));
        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() => cardInven.Open(0f, 400f, 0.5f));
        sequence.AppendInterval(0.5f);

        for (int i = 0; i < cards.cardsUI.Length; i++)
        {
            CardUI tempCard = cards.GetCardIndex(i);

            if (tempCard.property == null)
            {
                continue;
            }

            if ( i < 7)
            {
                sequence.AppendCallback(() => CardUpAnimation(tempCard));
                sequence.AppendInterval(0.2f);
            }
            else
            {
                sequence.AppendCallback(() => CardUpAnimation(tempCard, true));
                sequence.AppendInterval(0.1f);
            }
        }

        sequence.AppendCallback(() => desc.Open(-300f, 0f, 0.5f));
        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() => back.Open(300f, 0f, 0.5f));
    }

    void CardUpAnimation(CardUI card, bool isOut = false)
    {
        card.rectObject.Open(0f, Utils.GetRandomFloat(-200f, -400f), 0.5f);
        if (!isOut)
        {
            AudioManager.Instance.Play("GetProjectile");
        }
    }

    public void Setup(bool isStash = false)
    {
        loadOut.SetType(isStash);

        gameObject.GetComponent<CanvasGroup>().interactable = true;
        gameObject.SetActive(true);
        loadOut.SetText(currentV, maxV, true);
        SetTooltip();

        List<Property> temp = StageManager.Instance.OriginPackBase();

        
        for (int i = 0; i < temp.Count; i++)
        {
            CardUI tempCard = cards.GetCardIndex(i);
            tempCard.property = null;
            //tempCard.rectObject.Close(0f, 0f, 0f);

            tempCard.HandlerSetup(this);

        }

        cards.SetUp(temp, ClickType.HandleClick, false);
        cards.SetSize(0.65f);

        List<EnemyProperty> enemyProperties = PlayerManager.Instance.AlliesProperty();

        for (int i = 0; i < enemies.Length; i++)
        {
            enemies[i].SetOff();
        }

        for (int i = 0; i < enemyProperties.Count; i++)
        {
            enemies[i].SetUp(enemyProperties[i]);
            enemies[i].HandlerSetup(this);
        }


        List<Relics> relics = new List<Relics>();

        foreach (var relic in RelicsManager.Instance.relicInven.holdingRelics)
        {
            if (relic.isPackable)
            {
                relics.Add(relic);
            }
        }

        showRelics.EnsureCount(16);
        showRelics.SetHandler(relics, this);

        PanelAnimation();
    }

    public void SetOff(bool isStash = false)
    {
        sequence = DOTween.Sequence();

        gameObject.GetComponent<CanvasGroup>().interactable = false;

        //sequence.AppendCallback(() => background.Close(0f, 0f, 0.5f));
        sequence.AppendCallback(() => relicInven.Close(0f, -300f, 0.5f));
        sequence.AppendCallback(() => cardInven.Close(0f, 400f, 0.5f));
        sequence.AppendCallback(() => enemyInven.Close(-300f, 0f, 0.5f));
        sequence.AppendCallback(() => desc.Close(0f, -300f, 0.5f));
        sequence.AppendCallback(() => back.Close(300f, 0f, 0.5f));
        sequence.AppendInterval(0.5f);
        if (!isStash)
        {
            sequence.AppendCallback(() => LoadOutManager.Instance.enterM.OpenResult(true));
        }
        else
        {
            sequence.AppendCallback(() => LoadOutManager.Instance.enterM.SetGameEnd(false));
        }
            //sequence.AppendCallback(() => LoadingScene.LoadScene("MenuScene"));
        sequence.AppendCallback(() => gameObject.SetActive(false));

    }


    public void SetTooltip()
    {
        

        TooltipContent volumeTooltip = new TooltipContent();

        if (loadOut.isStash)
        {
            int floor = StageManager.Instance.floorSystem.FloorNumber + 1;
            int bonus = floor * 5;
            volumeTooltip.header = LocalizationManager.GetLocalizedText("StashVolumeTooltip-Header");

            string template = LocalizationManager.GetLocalizedText("StashVolumeTooltip-Description");
            volumeTooltip.content = string.Format(template,
                TextParsing.Coloring($"+{bonus} ", new Color(0f, 1f, 1f)),  // 하늘색
                TextParsing.Coloring($"{floor}F", Color.green)
            );
            volumeTooltipHandle.SetAddTooltip(volumeTooltip);
        }
        else
        {

            int money = StageManager.Instance.Moneys.Money;
            int bonus = Mathf.Min(money / 10, 50);  // 최대 50 제한
            int maxBonus = 50;

            int difficultyBonus = (int)(loadOut.difficultyCap * 100);

            volumeTooltip.header = LocalizationManager.GetLocalizedText("VolumeTooltip-Header");

            string template = LocalizationManager.GetLocalizedText("VolumeTooltip-Description");
            volumeTooltip.content = string.Format(template,
                TextParsing.Coloring($"+{bonus} ", new Color(0f, 1f, 1f)),  // 하늘색
                TextParsing.Coloring($"{money}G", Color.yellow),
                TextParsing.Coloring($"+{maxBonus}", new Color(0.66f, 0.66f, 0.66f)),  // 회색
                TextParsing.Coloring(LocalizationManager.GetLocalizedText($"DifficultyText-{StageManager.Instance.Difficulty}"), Utils.GetDifficultyColor(StageManager.Instance.Difficulty)),
                TextParsing.Coloring($"{difficultyBonus}", new Color(1f, 0.5f, 0f))
            );

            volumeTooltipHandle.SetAddTooltip(volumeTooltip);
        }



    }


    public bool HandleClick(EnemyProperty enemy)
    {
        if (loadOut.EnemyIn(enemy))
        {
            loadOut.SetText(currentV, maxV, true);
            return true;
        }
        else
        {
            loadOut.SetText(currentV, maxV, true);
            return false;
        }
    }
    
    public bool HandleClick(Property card)
    {
        if (loadOut.CardIn(card))
        {
            loadOut.SetText(currentV, maxV, true);
            return true;
        }
        else
        {
            loadOut.SetText(currentV, maxV, true);
            return false;
        }
    }

    public bool HandleClick(Relics relic)
    {
        if (loadOut.RelicIn(relic))
        {
            loadOut.SetText(currentV, maxV, true);
            return true;
        }
        else
        {
            loadOut.SetText(currentV, maxV, true);
            return false;
        }
    }
}
