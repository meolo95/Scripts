using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Merchant : MonoBehaviour
{
    //private RelicsList _relicsList;
    //public RelicsList relicList => _relicsList ??= AddressableManager.Instance.GetCached<RelicsList>("RelicList");

    public List<Relics> relicList;

    private PropertySO _propertySO;
    public PropertySO propertySO => _propertySO ??= AddressableManager.Instance.GetCached<PropertySO>("PropertySO");

    private RewardTable _rewardTable;
    public RewardTable rewardTable => _rewardTable ??= AddressableManager.Instance.GetCached<RewardTable>("RewardTable");

    TierTable currentTable;

    List<Property>[] TierList = new List<Property>[6];

    List<int>[] RelicTier = new List<int>[6];

    int level = 1;

    //int rerollMoney;
    int rerollLimit;
    int basicRerollMoney;

    int deletePrice;


    int levelMoney;

    int basicLevelMoney;

    public int maxLevel = 9;

    public void SetMaxLevel(int input)
    {
        maxLevel = input;
    }

    int[] levelUpTable = new int[12]
    {
        1, 2, 4, 8, 12, 16, 24, 32, 40, 48, 60, 80
    };

    public int LevelMoney
    {
        get
        {
            return levelMoney * levelUpTable[Level];
        }
        set
        {
            levelMoney = value;


            LevelCost.text = (LevelMoney).ToString();
            if (level == maxLevel)
            {
                LevelCost.text = "Max";
            }
        }
    }

    public int Level
    {
        get
        {
            return level;
        }
        set
        {
            level = value;
            RelicsManager.Instance.LevelUp(Level);

            currentTable = rewardTable.table[Level - 1];
            CumulativeP();
            lv.text = Level.ToString();

            LevelMoney = basicLevelMoney;

            if (!isTempTable)
            {
                currentTable = rewardTable.table[Level - 1];
                CumulativeP();
                SetTierText();
            }
        }
    }

    public void LevelUp()
    {
        if (levelLock.isLocked)
        {
            return;
        }

        if (Level < maxLevel)
        {
            if (Moneys.MoneySet(-LevelMoney))
            {
                Level++;

            }
        }
    }


    int[] cumulP;

    //int deletePrice = 10;

    bool isTempDeletePrice;
    int tempDeletePrice;

    public int DeletePrice
    {
        get
        { 
            if (isTempDeletePrice)
            {
                return tempDeletePrice;
            }
            return deletePrice; 
        }
        set
        {
            if (isTempDeletePrice)
            {
                tempDeletePrice = value;
                textDelete.text = tempDeletePrice.ToString();
            }
            else
            {
                deletePrice = value;
                textDelete.text = deletePrice.ToString();
            }
        }
    }

    public void DeleteIncrease()
    {
        isTempDeletePrice = false;
        DeletePrice += 20;
    }

    [SerializeField] TextMeshProUGUI textDelete;

    [SerializeField] TextMeshProUGUI lv;
    MoneyManu Moneys;

    [SerializeField] TextMeshProUGUI LevelCost;
    [SerializeField] TextMeshProUGUI rerollText;

    [SerializeField] TextMeshProUGUI rerollCountText;

    [SerializeField] UIBasic tutorialLRD;

    public void OpenLRDTutorial(bool check)
    {
        if (check)
        {
            tutorialLRD.Open(-300f, 0f, 0.5f);
        }
        else
        {
            tutorialLRD.Close(0f);
        }
    }

    public ShowCards cardSlot;

    CardUI[] cards;




    [SerializeField] TextMeshProUGUI[] cardMoney;

    //int levelMoney = -10;

    [SerializeField] RewardButton[] RewardButtons;

    public UIBasic selectWarning;
    public UIBasic rerollWarning;
    public UIBasic deleteWarning;

    public Locker levelLock;
    public Locker rerollLock;
    public Locker deleteLock;


    bool IsLocked = false;

    public KeyListSO[] keyList;
    private Property[] StartPack(KeyListSO keySO)
    {
        return keySO.keys
        .Select(id => propertySO.Property.FirstOrDefault(p => p.CardNumber == id))
        .Where(p => p != null)
        .ToArray();
    }

    private Property[] GetCards(int[] keys)
    {
        return keys
        .Select(id => propertySO.Property.FirstOrDefault(p => p.CardNumber == id))
        .Where(p => p != null)
        .ToArray();
    }

    public TextMeshProUGUI[] tierTexts;


    public void SetUp(MoneyManu Moneys)
    {
        relicList = RelicsManager.Instance.relicsPot;

        cards = cardSlot.GetCardUIs(3, true);
        cardSlot.AddSetup(ClickType.Add);

        this.Moneys = Moneys;
        lv.text = Level.ToString();


        DeletePrice = Moneys.deleteMoney;
        rerollLimit = Moneys.rerollLimit;
        basicRerollMoney = Moneys.rerollMoney;
        RerollMoney = basicRerollMoney;

        basicLevelMoney = Moneys.levelUpMoney;

        Level = 1;


        SetTable();
        LevelCost.text = Mathf.Abs(levelMoney).ToString();
        //GlobalEventManager.Instance.BattleEnd += PanelOn;
    }

    public void SaveSetUp(MoneyManu Moneys, StageSaveData save)
    {
        relicList = RelicsManager.Instance.relicsPot;

        cards = cardSlot.GetCardUIs(3, true);
        cardSlot.AddSetup(ClickType.Add);

        this.Moneys = Moneys;
        lv.text = Level.ToString();


        DeletePrice = Moneys.deleteMoney;
        rerollLimit = Moneys.rerollLimit;
        basicRerollMoney = Moneys.rerollMoney;
        RerollMoney = basicRerollMoney;

        basicLevelMoney = Moneys.levelUpMoney;

        Level = save.level;


        SetTable();
        LevelCost.text = Mathf.Abs(levelMoney).ToString();
    }

    public void SetMerchantCalculation(int rerollLimit, int basicRerollMoney, int addRerollCount, int basicLevelMoney, int tempLevelMoney, int tempDeletePrice)
    {
        if (rerollLimit != -1)
        {
            this.rerollLimit = rerollLimit;
        }

        if (basicRerollMoney != -1)
        {
            this.basicRerollMoney = basicRerollMoney;
        }

        if (addRerollCount != -1)
        {
            this.additionalRerollCount = addRerollCount;
        }

        if (basicLevelMoney != -1)
        {
            this.basicLevelMoney = basicLevelMoney;
            LevelMoney = basicLevelMoney;
        }

        if (tempLevelMoney != -1)
        {
            LevelMoney = tempLevelMoney;
        }

        if (tempDeletePrice != -1)
        {
            isTempDeletePrice = true;
            DeletePrice = tempDeletePrice;
        }
    }

    public void Saver(ref int rerollLimit, ref int basicRerollMoney, ref int deletePrice, ref int basicLevelMoney)
    {
        rerollLimit = this.rerollLimit;

        basicRerollMoney = this.basicRerollMoney;

        deletePrice = this.deletePrice;

        basicLevelMoney = this.basicLevelMoney;
    }

    public void RelicSet(int relicNumber)
    {
        foreach (var relics in RelicTier)
        {
            foreach (var temp in relics)
            {
                if (temp == relicNumber)
                {
                    relics.Remove(temp);
                    return;
                }
            }
            return;
        }
    }


    void SetTable()
    {
        currentTable = rewardTable.table[Level - 1];
        CumulativeP();
        for (int i = 0; i < TierList.Length; i++)
        {
            TierList[i] = new List<Property>();
            RelicTier[i] = new List<int>();
        }

        foreach (var property in propertySO.GetFilteredProperties())
        {
            TierList[property.Tier - 1].Add(property);
        }


        foreach (var relic in relicList)
        {
            if (!relic.isEvent)
            {
                if (relic.unLock <= LoadOutManager.Instance.progresser.GetUnlockLevel())
                {
                    RelicTier[relic.Tier - 1].Add(relic.relicNumber);
                }
            }
        }
        SetTierText();

    }

    public void SetTierText()
    {
        for (int i = 0; i < tierTexts.Length; i++)
        {
            tierTexts[i].text = currentTable.tier[i].ToString() + "%";
        }
    }

    public void DeletePanel()
    {
        if (deleteLock.isLocked)
        {
            return;
        }

        if (StageManager.Instance.OriginBase().Count <= 6)
        {
            deleteWarning.OpenThenClose(0f, 0f, 0.5f, 2f);
            AudioManager.Instance.Play("TargetBlock");
            return;
        }


        IngameUIManager.Instance.MerchantRemoveDeck();
        ReinforceManager.Instance.isPriced = true;
    }

    

    int rerollMoney = 2;
    int RerollMoney { get { return rerollMoney; } set { rerollMoney = value; rerollText.text = rerollMoney.ToString(); } }

    int rerollCount = 0;

    int RerollCount { get { return rerollCount; } set { rerollCount = value; rerollCountText.text = rerollCount.ToString(); } }

    int additionalRerollCount = 0;


    public bool isCardChoosen;

    public void ReRollCard()
    {
        if (rerollLock.isLocked)
        {
            return;
        }

        if (isCardChoosen)
        {
            return;
        }

        if (RerollCount <= 0)
        {
            rerollWarning.OpenThenClose(0f, 0f, 0.5f, 2f);
            AudioManager.Instance.Play("TargetBlock");
            return;
        }

        if (Moneys.MoneySet(-RerollMoney))
        {
            HashSet<int> usedCardNumbers = new HashSet<int>();


            for (int i = 0; i < cards.Length; i++)
            {
                Property item;
                do
                {
                    item = GetItem(); // 랜덤 뽑기
                } while (usedCardNumbers.Contains(item.cardNumber)); // cardNumber 중복 검사

                usedCardNumbers.Add(item.cardNumber);


                cards[i].SetUp(item);
                cards[i].rectObject.Close(0f, 0f, 0f);
                cards[i].rectObject.Open(0f, Utils.GetRandomFloat(0f, -300f), 1f);
                //cardMoney[i].text = "$" + item.money.ToString();
            }
            RerollCount--;
            //RerollMoney *= 2;
        }
    }

    public void SetCard(bool isElite = false)
    {

        if (isCardChoosen)
        {
            return;
        }

        if (isElite)
        {
            EliteMerchant();
        }

        HashSet<int> usedCardNumbers = new HashSet<int>();


        for (int i = 0; i < cards.Length; i++)
        {
            Property item;
            do
            {
                item = GetItem(); // 랜덤 뽑기
            } while (usedCardNumbers.Contains(item.cardNumber)); // cardNumber 중복 검사

            usedCardNumbers.Add(item.cardNumber);


            cards[i].SetUp(item);
            cards[i].rectObject.Close(0f, 0f, 0f);
            cards[i].rectObject.Open(0f, Utils.GetRandomFloat(0f, -300f), 1f);
            //cardMoney[i].text = "$" + item.money.ToString();
        }
        //RerollMoney *= 2;
    }

    public void SetCard(Property[] selectedCards)
    {
        if (isCardChoosen)
        {
            return;
        }

        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].gameObject.SetActive(false);
            //cardMoney[i].text = "$" + item.money.ToString();
        }

        for (int i = 0; i < selectedCards.Length; i++)
        {
            Property item = selectedCards[i];
            cards[i].SetUp(item);
            cards[i].rectObject.Close(0f, 0f, 0f);
            cards[i].rectObject.Open(0f, Utils.GetRandomFloat(0f, -300f), 1f);
            //cardMoney[i].text = "$" + item.money.ToString();
        }
    }


    public void SelectCard(CardUI cardui)
    {
        isCardChoosen = true;
        for (int i = 0; i < cards.Length; i++)
        {
            //cards[i].gameObject.GetComponent<UIBasic>().Close(0f, -300f, 0.5f);

            cards[i].rectObject.Close(0f, -300f, 0.5f);

            //cardMoney[i].text = "$" + item.money.ToString();
        }
    }


    public void Lock()
    {
        IsLocked = !IsLocked;
    }

    public void PanelOn(bool isElite = false)
    {
        IngameUIManager.Instance.TwoBack.Open(0f, 0f, 1f);
        IngameUIManager.Instance.RewardPanelOC();


        RerollMoney = basicRerollMoney;

        RerollCount = rerollLimit + additionalRerollCount;

        additionalRerollCount = 0;

        isCardChoosen = false;

        if (StageManager.Instance.IsTutorial())
        {
            SetCard(GetCards(TutorialManager.Instance.GetKeyPool()));

            if (TutorialManager.Instance.tutorialBattleNumber > 3)
            {
                OpenLRDTutorial(true);
            }
            else
            {
                OpenLRDTutorial(false);
            }

                return;
        }

            SetCard(isElite);
    }

    public UIBasic relicPanel;
    public void RelicPanelOn()
    {
        relicPanel.Open(0f, 0f, 0.5f);
    }

    public void RelicToPanel()
    {
        relicPanel.Close(0f, 0f, 0f);

        PanelOn(true);
    }

    public void RelicReroll()
    {
        List<Relics> tempList = new List<Relics>();

        for (int i = 0; i < 3; i++)
        {
            Relics newRelic = GetRelic();
            RewardButtons[i].SetUp(newRelic);
            tempList.Add(newRelic); // 선택된 Relic을 추가
        }

        foreach (var temp in tempList)
        {
            RelicIn(temp);
        }


    }

    RewardButton selectedRelic;

    public void SelectRelic(RewardButton button)
    {
        selectedRelic = button;

        foreach (var rButton in RewardButtons)
        {
            rButton.deco.isSelected = false;
        }

        selectedRelic.deco.isSelected = true;
    }

    public void RelicIn(Relics relic)
    {
        RelicTier[relic.Tier - 1].Add(relic.relicNumber);
    }


    public void RelicSetOff()
    {
        selectedRelic = null;

        RewardButtons[0].SetOff();
        RewardButtons[1].SetOff();
        RewardButtons[2].SetOff();
    }

    public void GetRelicReward()
    {
        if (selectedRelic != null)
        {
            Relics relic = selectedRelic.relics;
            StageManager.Instance.AddOrigin(relic);
            RelicSetOff();
            ToolTipManager.Instance.HideAllTooltip();
        }
    }




    public void RewardDeActive()
    {
        IngameUIManager.Instance.TwoBack.Close(0f, 0f, 1f);
        IngameUIManager.Instance.RewardPanelOC();

        LevelMoney = basicLevelMoney;
        TableNormalize();
        //RelicSetOff();
    }


    public void CardSelectTurn()
    {
        //IngameUIManager.Instance.CardRewardPanelOC();
        //ReRollCard();
    }

    public void AfterSelect()
    {
        //RerollMoney = 0;
        //IngameUIManager.Instance.CardRewardPanelOC();
    }

    public bool BuyCard(Property property)
    {
        if (Moneys.MoneySet(-property.money))
        {
            StageManager.Instance.AddOrigin(property);
            return true;
        }
        return false;
    }

    public bool SellCard(Property property)
    {
        if (Moneys.MoneySet(-property.money * 10))
        {
            StageManager.Instance.OriginRemove(property);
            return true;
        }
        return false;
    }

    public void RemoveCard(Property property)
    {
        StageManager.Instance.OriginRemove(property);
    }

    public Property ChangeCard(Property property)
    {
        StageManager.Instance.OriginRemove(property);
        Property temp = GetRandomCard();
        StageManager.Instance.AddOrigin(temp);
        return temp;
    }

    public Property RandomCardFromOrigin()
    {
        if (StageManager.Instance.OriginBase().Count == 0)
        {
            return null;
        }

        Property temp = StageManager.Instance.OriginBase()[Utils.GetRandomIndex(0, StageManager.Instance.OriginBase().Count)];
        return temp;
    }

    public Property RandomCardFromOriginEnforce()
    {
        List<Property> tempList = StageManager.Instance.OriginEnforceBase();

        if (tempList.Count == 0)
        {
            return null;
        }

        Property temp = tempList[Utils.GetRandomIndex(0, tempList.Count)];
        return temp;
    }


    public Property GetRandomCard()
    {
        return propertySO.GetRandomCard();
    }

    public Property GetRandomCardOverTier(int tier)
    {
        return propertySO.GetMoreTierRandomCard(tier);
    }

    public Property AddRandomCard(int enforce)
    {
        Property temp = GetRandomCard();
        temp.enforce = enforce;
        StageManager.Instance.AddOrigin(temp);
        return temp;
    }

    public Property RemoveRandomCard()
    {
        if (StageManager.Instance.OriginBase().Count == 0)
        {
            return null;
        }

        Property temp = RandomCardFromOrigin();
        StageManager.Instance.OriginRemove(temp);
        return temp;
    }

    public List<Property> BasicStart(int index)
    {
        List<Property> baseTemp = new List<Property>();

        foreach (var card in StartPack(keyList[index]))
        {
            Property temp = Instantiater.Instance.CardInstantiate(card);

            baseTemp.Add(temp);
        }

        return baseTemp;
    }
    public List<Property> TutorialStart()
    {
        List<Property> baseTemp = new List<Property>();

        foreach (var card in StartPack(TutorialManager.Instance.tutorialKeys))
        {
            Property temp = Instantiater.Instance.CardInstantiate(card);

            baseTemp.Add(temp);
        }

        return baseTemp;
    }

    public Property GetItem()
    {
        int tier = GetRandomTier();
        int index = Random.Range(0, TierList[tier].Count);

        return TierList[tier][index];
    }

    public Relics GetRelic()
    {
        int tier = GetRandomTier();


        void TierCheck()
        {
            if (RelicTier[tier].Count == 0)
            {
                if (tier != 5)
                {
                    tier++;
                }
                else
                {
                    tier = 0;
                }

                TierCheck();

            }
        }

        

        TierCheck();

        int index = Random.Range(0, RelicTier[tier].Count);

        int number = RelicTier[tier][index];

        Relics temp = RelicsManager.Instance.RelicByNumber(number);

        RelicTier[tier].Remove(number);

        return temp;
    }

    public void TableNormalize()
    {
        currentTable = rewardTable.table[Level - 1];
        CumulativeP();
        SetTierText();
        isTempTable = false;
    }

    bool isTempTable;
    public void EliteMerchant()
    {
        currentTable = rewardTable.table[10];
        CumulativeP();
        SetTierText();
        isTempTable = true;
    }

    void CumulativeP()
    {
        cumulP = new int[6];
        cumulP[0] = currentTable.tier[0];

        for (int i = 1; i < 6; i++)
        {
            cumulP[i] = cumulP[i - 1] + currentTable.tier[i];
        }
    }

    int GetRandomTier()
    {
        int randomValue = Random.Range(1, 101);

        for (int i = 0; i < cumulP.Length; i++)
        {
            if (randomValue <= cumulP[i])
            {
                return i;
            }
        }

        return currentTable.tier[0];
    }

}
