using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MoneyManu : MonoBehaviour
{
    int firstMoney = 65;

    int money;

    //int bankMoney;

    [SerializeField] NumberAnimation moneytext;
    [SerializeField] NumberAnimation moneytext2;

    [SerializeField] NumberAnimation bankMoneytext;

    int basicValue = 11;

    int basicMoney;

    public UIToolTipHandle moneyIcon;
    public UIToolTipHandle bankIcon;

    public float moneyRate;
    //public float bankRate;

    public int maxInterest;

    public int BasicIncome
    {
        get { return basicMoney; }
        set
        {
            basicMoney = value;
            SetTooltip();
        }
    }

    public void AddIncome(int amount)
    {
        BasicIncome = basicValue + amount;
    }

    public int Money
    {
        get { return money; }
        private set
        {
            money = value;
            moneytext.Set(money);
            moneytext2.Set(money);

            SetTooltip();
        }
    }



    public int rerollMoney;
    public int deleteMoney;
    public int levelUpMoney;
    public int rerollLimit;


    public void SetUp(int difficulty)
    {
        maxInterest = 16 - (difficulty * 2);

        firstMoney -= (difficulty * 5); 

        Money = firstMoney;
        basicValue -= (difficulty);
        BasicIncome = basicValue;

        rerollMoney = 4;
        deleteMoney = 50;
        levelUpMoney = 10;
        rerollLimit = 4;
    }

    public void SetUp(int money, int basicIncome, float moneyRate, int maxInterest, int rerollLimit, int rerollMoney, int deleteMoney, int basicLevelMoney, int difficulty)
    {
        this.maxInterest = maxInterest;

        Money = money;
        basicValue -= (difficulty * 2);
        BasicIncome = basicIncome;
        //Money += bankMoney;


        this.moneyRate = moneyRate;

        this.rerollLimit = (rerollLimit == 0) ? 4 : rerollLimit;
        this.rerollMoney = (rerollMoney == 0) ? 4 : rerollMoney;
        this.deleteMoney = (deleteMoney == 0) ? 50 : deleteMoney;

        levelUpMoney = (basicLevelMoney == 0) ? 10 : basicLevelMoney;
    }

    public bool MoneyCheck(int input)
    {
        if (input <= Money)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool MoneySet(int input)
    {
        if ( input < 0)
        {
            if (Money >= Mathf.Abs(input))
            {
                Money += input;
                ActionQueueManager.Instance.EnqueueVoidAction(() => UIEffectManager.Instance.VFXPull("GoldCoinExplosion", new Vector3(960f, 980f, 0f), Mathf.Max(1, (int)(-input / 10)), 5));
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            Money += input;
            //UIEffectManager.Instance.VFXPull("MoneyTrail", new Vector3(960f, 540f, 0f), new Vector3(960f, 510f + 540f, 0f), 1f);

            ActionQueueManager.Instance.EnqueueVoidAction(() => UIEffectManager.Instance.VFXPull("GoldCoinExplosion", new Vector3(960f, 980f, 0f), Mathf.Max(1, (int)(input / 10)), 5));
            return true;
        }
    }

    public int BasicInterest()
    {
        int basicInterest = Mathf.Min((int)(Money * moneyRate), maxInterest);
        return basicInterest;
    }

    public void Interest()
    {
        MoneySet(BasicInterest());

    }

    public void AddInterest(int addMoneyRate)
    {
        moneyRate += addMoneyRate * 0.01f;

        SetTooltip();
    }

    public void SetInterest(int addMoneyRate)
    {
        if (addMoneyRate != -1)
        {
            moneyRate = addMoneyRate * 0.01f;
        }


        SetTooltip();
    }

    public void AddMaxInterest(int input)
    {
        maxInterest += input;
        SetTooltip();
    }

    public void SetMaxInterest(int input)
    {
        maxInterest = input; SetTooltip();
    }


    public void GetBasicMoney()
    {
        Money += BasicIncome;
    }


    void SetTooltip()
    {
        TooltipContent moneyInterest = new TooltipContent();


        moneyInterest.header = LocalizationManager.GetLocalizedText("MoneyInterest-Header");
        //moneyInterest.header = "이자율";
        //bankInterest.header = "이자율";


        int interestMoney = BasicInterest();     // 현재 골드의 이자 계산


        // content 설정
        //moneyInterest.content = $"기본 골드 {TextParsing.Coloring("+10G", Color.yellow)} \n이자 {TextParsing.Coloring($"+{interestMoney}G", Color.yellow)} (보유 골드의 {moneyRate * 100}%) ";
        //bankInterest.content = $"은행 이자 {TextParsing.Coloring($"+{interestBank}G", Color.yellow)} (투자 골드의 {bankRate * 100}%)";

        string moneyContentTemplate = LocalizationManager.GetLocalizedText("MoneyInterest-Description");
        moneyInterest.content = string.Format(moneyContentTemplate,
            TextParsing.Coloring($"+{BasicIncome}G", Color.yellow),
            TextParsing.Coloring($"+{interestMoney}G", Color.yellow),
            moneyRate * 100,
            TextParsing.Coloring($"+{maxInterest}G", Color.yellow));


        moneyIcon.SetAddTooltip(moneyInterest);
    }

}
