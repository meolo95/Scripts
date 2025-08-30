using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyTooltipPanel : EnemyEscape
{
    public TextMeshProUGUI name;
    public TextMeshProUGUI MaxHp;
    public TextMeshProUGUI description;
    public TextMeshProUGUI buff;
    public Image element;


    public Image[] buffSprites;
    public TextMeshProUGUI[] buffNums;

    public Sprite[] eType;

    public override void SetUp(EnemyProperty enemy)
    {
        base.SetUp(enemy);

        name.text = enemy.Name;
        MaxHp.text = enemy.HP.ToString();
        description.text = LocalizationManager.GetLocalizedText(enemy.description);
        BuffDescription(enemy);
        ElementIcon(enemy.ElementType);

    }

    public void ElementIcon(ElementType type)
    {
        switch(type)
        {
            case ElementType.Normal:
                element.sprite = eType[0]; break;
            case ElementType.Fire:
                element.sprite = eType[1]; break;
            case ElementType.Water:
                element.sprite = eType[2]; break;
            case ElementType.Lightning:
                element.sprite = eType[3]; break;
            case ElementType.Wind:
                element.sprite = eType[4]; break;
            case ElementType.Earth:
                element.sprite = eType[5]; break;
        }
    }

    string buffNames;

    public void BuffDescription(EnemyProperty enemy)
    {
        //StringBuilder StringDescription = new StringBuilder();

        foreach (var bSprite in buffSprites)
        {
            bSprite.gameObject.SetActive(false);

        }
        foreach (var bNum in buffNums)
        {
            bNum.gameObject.SetActive(false);
        }


        int count = 0;

        
        if (enemy.IsElite)
        {
            foreach (var buff in enemy.EliteBuffs)
            {

                buffSprites[count].sprite = BuffListManager.Instance.BuffSprite(buff.Key);
                buffNums[count].text = buff.Value.ToString();

                buffSprites[count].gameObject.SetActive(true);
                buffNums[count].gameObject.SetActive(true);

                count++;
            }
        }
        else
        {
            foreach (var buff in enemy.FirstBuffs)
            {

                buffSprites[count].sprite = BuffListManager.Instance.BuffSprite(buff.Key);
                buffNums[count].text = buff.Value.ToString();

                buffSprites[count].gameObject.SetActive(true);
                buffNums[count].gameObject.SetActive(true);

                count++;
            }
        }

        
        //buff.text = StringDescription.ToString();

        //buffNames = StringDescription.ToString();

    }

    


    public override void PointEnterTooltip()
    {
        IsTooltipOn = true;
        //ToolTipManager.Instance.KeywordsCheck(buffNames, gameObject.GetComponent<RectTransform>());

        ToolTipManager.Instance.ShowTooltipRect(ReturnToolTips(), gameObject.GetComponent<RectTransform>().position, 0f, 0f, false);

        AudioManager.Instance.Play("CardUIOn");
    }
    public override void PointExitTooltip()
    {
        IsTooltipOn = false;
        ToolTipManager.Instance.HideAllTooltip();
    }

    public override List<TooltipContent> ReturnToolTips()
    {
        List<TooltipContent> contents = new List<TooltipContent>();


        if (enemy.IsElite)
        {
            foreach (var buff in enemy.EliteBuffs)
            {
                Buffs temp = BuffListManager.Instance.GetBuff(buff.Key);
                contents.Add(temp.ToolTip(buff.Value));
            }
        }
        else
        {
            foreach (var buff in enemy.FirstBuffs)
            {
                Buffs temp = BuffListManager.Instance.GetBuff(buff.Key);
                contents.Add(temp.ToolTip(buff.Value));
            }
        }
        return contents;
    }
}
