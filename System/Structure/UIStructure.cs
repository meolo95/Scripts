using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEngine;
using System;
using Unity.Mathematics;
using System.Reflection;
using System.Net;
using DamageNumbersPro;

[System.Serializable]
public class UIStructure
{
    public HighlightText hpText;
    public HighlightText shieldText;
    public HighlightText MhpText;

    //public TextMeshPro hpBar;//
    //public TextMeshPro shieldBar;//
    //public TextMeshPro MaxHp;
    public LineCell cell;
    public Structure structure;
    public HpBar bar;

    public UIBasic shieldUIs;

    int predemage;

    public TextMeshPro PreDemage;
    public TextMeshPro PrePercentage;

    public TextMeshPro PreMoney;
    public TextMeshPro PreMoneyPercent;

    public TextMeshPro EffectiveText;
    public TextMeshPro ElementIconText;

    //public TextMeshPro PreShieldBar;

    int UIh; // 이게 0이되었을때, setactive false가 된다.
    int UIMH;
    int UIshield = 0;
    Vector3 offset = new Vector3(0.5f, 0.5f, 0f);

    public void AwakeSetup(Structure structrue)
    {
        this.structure = structrue;
    }

    public void SetUp(int Hp, int Shield, int maxHp)
    {
        shieldUIs.Close(0f);
        int dis = -UIh + Hp;
        int shielddis = -UIshield + Shield;
        UIh = Hp;
        UIMH = maxHp;
        if (UIh > UIMH)
        {
            UIh = UIMH;
        }
        UIshield = Shield;
        EnQueueUI();

        //EnQueueText(dis + shielddis, false);
    }
    
    public void BarSetUp(int Hp, int Shield, int maxHp)
    {
        int dis = -UIh + Hp;
        int shielddis = -UIshield + Shield;
        UIh = Hp;
        UIMH = maxHp;
        if (UIh > UIMH)
        {
            //UIh = UIMH;
        }
        UIshield = Shield;
        EnQueueUI();

        if (shielddis == 0)
        {

        }
        else if (shielddis > 0)
        {
            ActionQueueManager.Instance.EnqueueVoidAction(() => shieldUIs.Open(0f, 0.2f, 0.3f));
        }
        else
        {
            if (UIshield == 0)
            {
                ActionQueueManager.Instance.EnqueueVoidAction(() => shieldUIs.Close(0.3f));
            }
        }
    }

    public void UISetUp(int Hp, int Shield, int maxHp)
    {
        int dis = -UIh + Hp;
        int shielddis = -UIshield + Shield;
        UIh = Hp;
        UIMH = maxHp;
        if (UIh > UIMH)
        {
            //UIh = UIMH;
        }
        UIshield = Shield;
        EnQueueUI();

        if (dis == 0)
        {

        }
        else if (dis > 0)
        {
            EnQueueInt(dis, Color.green);
        }
        else
        {
            EnQueueInt(dis, Color.red);
        }
        
        if (shielddis == 0)
        {

        }
        else if (shielddis > 0)
        {
            ActionQueueManager.Instance.EnqueueVoidAction(() => shieldUIs.Open(0f, 0.2f, 0.3f));

            EnQueueTextInput(LocalizationManager.GetLocalizedText("Shield01-Exception"), shielddis, Color.white);
        }
        else
        {
            if (UIshield == 0)
            {
                ActionQueueManager.Instance.EnqueueVoidAction(() => shieldUIs.Close(0.3f));
            }
            EnQueueText(LocalizationManager.GetLocalizedText("Shield00-Exception"), Color.gray);
        }



        if (UIh < Hp)
        {
            //EnQueueText(dis, true);
        }
        else
        {
            if (UIshield >= Shield)
            {

                if (Shield == 0)
                {
                    //ActionQueueManager.Instance.EnqueueVoidAction(() => shieldUIs.Close(0.3f));
                }

                //EnQueueText(dis + shielddis, false);
            }
            else
            {
               // ActionQueueManager.Instance.EnqueueVoidAction(() => shieldUIs.Open(0f, 0.2f, 0.3f));
                

                //EnQueueText(dis, false);
                //EnQueueText(shielddis, false);

                //EnQueueUI(dis + shielddis, true);
            }
        }

        
    }

    public void ElementWeakIcon(ElementType type)
    {
        if (type != ElementType.Normal)
        {
            ElementIconText.text = $"{Utils.GetElementIcon(type)}x1.5";
            ElementIconText.gameObject.SetActive(true);
        }
    }

    public void ElementEffective()
    {
        EffectiveText.text = $"<incr>{LocalizationManager.GetLocalizedText("EffectiveText")}</>";
        EffectiveText.gameObject.SetActive(true);
    }


    int prepercentage = 0;
    int totalBasedemage = 0;
    
    public void Predict(int input, int Hp, int Shield, int maxHp, int percentage)
    {
        predemage += input;

        prepercentage += input * percentage;

        PreDemage.text = "-" + predemage.ToString() + "";


        int per;
        if (predemage != 0)
        {
            per = prepercentage / predemage;
        }
        else
        {
            per = percentage;
        }
        
        if (per > 99)
        {
            Color plus = new Color(0.4f, 1f, 0.38f, 1f);
            
            PrePercentage.text = TextParsing.Coloring(per.ToString() + "%", plus);
        }
        else
        {
            Color plus = new Color(1f, 0.42f, 0.38f, 1f);

            PrePercentage.text = TextParsing.Coloring(per.ToString() + "%", plus);
        }

        bar.PreChange(Hp, predemage, Shield, maxHp);

        if (Shield <= predemage)
        {
            //bar.OnPreChanged(Hp - predemage + Shield, maxHp);
            
            //bar.PreChange(Hp, predemage, Shield, maxHp);
        }
    }
    public void PredictBack()
    {
        predemage = 0;
        prepercentage = 0;
        PreDemage.text = "";
        PrePercentage.text = "";
        EffectiveText.gameObject.SetActive(false);
        ElementIconText.gameObject.SetActive(false);
        bar.PreOff();
    }

    public void MoneyPredict(int input, int percent)
    {
        PreMoney.text = input.ToString() + "G";
        PreMoneyPercent.text = percent.ToString() + "%";
    }
    public void MoneyPredictBack()
    {
        PreMoney.text = "";
        PreMoneyPercent.text = "";
    }

    

    public void EnQueueUI()
    {
        int currentUIh = UIh;
        int currentUIshield = UIshield;
        int currentMaxHp = UIMH;
        ActionQueueManager.Instance.EnqueueAction(() => HpShieldText(currentUIh, currentUIshield, currentMaxHp));
    }


    void EnQueueTextInput(string text, int number, Color color)
    {
        int currentNumber = number;
        ActionQueueManager.Instance.EnqueueVoidAction(() => StringIntSpawn(text, currentNumber, color));
    }
    void EnQueueText(string text, Color color)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => StringSpawn(text, color));
    }
    void EnQueueInt(int number, Color color)
    {
        int currentNumber = number;
        ActionQueueManager.Instance.EnqueueVoidAction(() => IntSpawn( currentNumber, color));
    }

    void EnQueueText(int dis, bool isHpUp)
    {
        int currentdis = dis;
        ActionQueueManager.Instance.EnqueueAction(() => HpReduce(currentdis, isHpUp));
    }

    public IEnumerator HpShieldText(int currentUIh, int currentUIshield, int currentMaxHp)
    {
        bar.OnHpChanged(currentUIh, currentMaxHp);
        bar.OnShieldChanged(currentUIshield, currentMaxHp);
        hpText.SetText(currentUIh.ToString());
        MhpText.SetText(currentMaxHp.ToString());
        if (currentUIshield == 0)
        {
            shieldText.SetText("");
        }
        else
        {
            shieldText.SetText(currentUIshield.ToString());
        }

        yield return null;
    }
    public IEnumerator HpReduce(int dis, bool IsGreen = false)
    {
        //ObjectPool.Instance.Pull("DemageNumber", cell.transform.position + offset, new Vector3(0.3f, 0.3f, 0.3f), Quaternion.identity).GetComponent<HitNumber>().SetUp(dis, IsGreen);
        
        DamageNumber number = ObjectPool.Instance.damageNumber.Spawn(cell.transform.position + offset, PlusAdd(dis));

        if (dis > 0)
        {
            if (IsGreen)
            {
                number.SetColor(Color.green);
            }
            else
            {
                number.SetColor(Color.grey);
            }
        }
        else
        {
            number.SetColor(Color.red);
        }

        yield return null;
    }

    public void IntSpawn(int dis, Color color)
    {
        ObjectPool.Instance.damageNumber.Spawn(cell.transform.position + offset, PlusAdd(dis)).SetColor(color);
    }
    public void StringSpawn(string text, Color color)
    {
        ObjectPool.Instance.damageNumber.Spawn(structure.transform.position + offset, text).SetColor(color);
    }

    public void StringIntSpawn(string text, int dis, Color color)
    {
        ObjectPool.Instance.damageNumber.Spawn(cell.transform.position + offset, text + PlusAdd(dis)).SetColor(color);
    }

    string PlusAdd(int dis)
    {
        if (dis > 0)
        {
            string output = "+" + dis.ToString();
            return output;
        }
        else
        {
            string output = dis.ToString();
            return output;
        }
    }


    public virtual void UIDieCheck()
    {
        if (UIh <= 0)
        {
            UIh = 0;
        }
        //gameObject.SetActive(false);
    }

    public void InstructTooltip()
    {
        EnQueueText(LocalizationManager.GetLocalizedText("Instruct-Exception"), Color.gray);
    }

}
