using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class IngameUIManager : MonoBehaviour
{
    public static IngameUIManager Instance;

    enum IngameBoard { Battle, eventPanel}
    enum IngameUI { none, deck, grave, reward, rewardCard, origin, map}

    IngameUI PresentUI;
    IngameBoard PresentBoard;

    [SerializeField] UIBasic AllBack;

    [SerializeField] UIBasic Hp;
    [SerializeField] UIBasic Floor;
    [SerializeField] UIBasic Level;
    [SerializeField] UIBasic Money;
    [SerializeField] UIBasic Tax;
    [SerializeField] UIBasic Assasin;



    [SerializeField] UIBasic ManaStone;
    [SerializeField] UIBasic GoldStone;
    [SerializeField] UIBasic HeroStone;
    //[SerializeField] UIBasic TurnButton;
    //[SerializeField] UIBasic StartButton;

    [SerializeField] UIBasic StartArrow;
    [SerializeField] UIBasic ZeroDescription;
    [SerializeField] UIBasic OneDescription;
    [SerializeField] UIBasic TwoDescription;



    public UIBasic ZeroBack;


    [SerializeField] UIBasic turnButton;
    [SerializeField] UIBasic Deck;
    [SerializeField] UIBasic Grave;
    [SerializeField] UIBasic Relics;

    [SerializeField] UIBasic Map;
    [SerializeField] UIBasic Back;
    [SerializeField] UIBasic Front;

    public UIBasic TwoBack;

    [SerializeField] UIBasic RewardPanel;
    //[SerializeField] UIBasic CardRewardPanel;

    [SerializeField] UIBasic FloorPanel;

    [SerializeField] UIBasic EventPanel;

    [SerializeField] UIBasic DeckPanel;

    [SerializeField] BackGroundBasic FrontB;

    [SerializeField] UIObjectBasic batches;


    [SerializeField] UIBasic ReinforcePanel;


    [SerializeField] UIBasic AlliesPanel;

    [SerializeField] UIBasic RelicsInvenPanel;

    [SerializeField] UIBasic ElementPanel;

    [SerializeField] UIBasic EyeButton;
    

    public ShowCards cardPanel;
    //public ShowCards cardSellPanel;
    public ShowCards cardManuPanel;

    //public AlliesPanel alliesPanel;

    public DetailPresent present;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        //RelicsClose();
    }

    


    public void AllBackOn()
    {
        AllBack.Open(0f, 0f, 0f);
    }
    public void AllBackOff()
    {
        AllBack.Close(0f, 0f, 0f);
    }

    public void BatchOC()
    {
        batches.CheckOpenClose(-200f, 0f, 1f);
    }

    public void ManaOC()
    {
        ManaStone.CheckOpenClose(-200f, 0f, 1f);
    }
    public void GoldOC()
    {
        GoldStone.CheckOpenClose(-200f, 0f, 1f);
    }
    
    public void DeckOC()
    {
        Deck.CheckOpenClose(-300f, 0f, 1f);
    }
    public void GraveOC()
    {
        Grave.CheckOpenClose(300f, 0f, 1f);
    }
    public void RelicsOC()
    {
        Relics.CheckOpenClose(193f, 0f, 1f, Ease.OutCirc, false);
    }
    public void RelicsOCFast()
    {
        Relics.CheckOpenClose(193f, 0f, 0.3f, Ease.OutCirc, false);
    }

    public void BattleReady(bool check)
    {
        if (check)
        {
            StartArrow.Open(0f, 0f, 0f);
        }
        else
        {
            StartArrow.Close(0.5f);
        }
    }


    public void ReadyZero()
    {
        ZeroDescription.Open(0f, -100f, 0.5f);

        StartArrow.Close(0f, 0f, 0.5f);
        OneDescription.Close(100f, 0f, 0.5f);
    }
    public void ReadyOne()
    {
        StartArrow.Open(0f, 0f, 0.5f);
        OneDescription.Open(100f, 0f, 0.5f);
        ZeroDescription.Close(0f, -100f, 0.5f);
    }
    public void ReadyTwo()
    {
        ZeroDescription.Close(0f, -100f, 0.5f);

        StartArrow.Close(0f, 0f, 0.5f);
        OneDescription.Close(100f, 0f, 0.5f);
    }

    public void Guide()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.AppendCallback(() => TwoDescription.Open(0f, 0f, 0.5f));
        sequence.AppendInterval(3f);
        sequence.AppendCallback(() => TwoDescription.Close(0f, 0f, 0.5f));
    }


    public void DeckPanelOC()
    {
        DeckPanel.CheckOpenClose(0f, 0f, 0.2f);
    }



    public GameObject mapBack;
    public GameObject blocker;

    
    public void MapOC()
    {
        if (!Map.IsOn)
        {
            //CardPanelOff();
            Back.Open(0f, 0f, 0.5f);
            Map.Open(0, 150f, 0.5f);
            ButtonDown(1);
            //mapBack.SetActive(true);
            //blocker.SetActive(true);

        }
        else
        {
            Back.Close(0f, 0f, 0.5f);
            Map.Close(0, 150f, 0.5f);
            ButtonUp(1);
            //mapBack.SetActive(false);
            //blocker.SetActive(false);
        }
    }

    public bool isFirstMap;
    
    public void MapOpen()
    {
        if (!Map.IsOn)
        {
            //CardPanelOff();
            Back.Open(0f, 0f, 0.5f);
            Map.Open(0, 150f, 0.5f);
            ButtonDown(1);

            //TutorialManager.Instance.AllBackOn(true, 1f, 0);

            if (isFirstMap)
            {
                ActionQueueManager.Instance.EnqueueVoidActionAfter(FloorOpenClose, 2.4f);
                isFirstMap = false;
            }
            ActionQueueManager.Instance.EnqueueVoidAction(TutorialManager.Instance.WindowOpen);

            //mapBack.SetActive(false);
            //blocker.SetActive(false);
        }
    }
    public void MapClose(float time = 0.5f)
    {
        if (Map.IsOn)
        {
            Back.Close(0f, 0f, 0.5f);
            Map.Close(0, 150f, time);
            ButtonUp(1);

            //mapBack.SetActive(false);
            //blocker.SetActive(false);
        }
    }

    public GameObject allBlock;
    public void Block(bool check)
    {
        allBlock.SetActive(check);
    }

    public void FloorOpenClose()
    {
        Sequence sequence = DOTween.Sequence();
        //sequence.AppendCallback(() => FloorPanel.OpenScale(1f, 0.5f, 1f, 1f, 0.5f));
        sequence.AppendCallback(() => blocker.SetActive(true));
        sequence.AppendCallback(() => FloorPanel.Open(0f, 0f, 0.5f));
        sequence.AppendInterval(2.5f);
        sequence.AppendCallback(() => FloorPanel.Close(0f, 0f, 0.5f));
        sequence.AppendCallback(() => blocker.SetActive(false));
        //sequence.AppendCallback(() => TutorialManager.Instance.WindowOpen());
        //sequence.AppendCallback(() => FloorPanel.CloseScale(1f, 0f, 0.5f));
    }

    public void TwoFadeOnOff(float endValue, bool check, float time)
    {
        TwoBack.FadeOnOff(endValue, check, time);
    }
    public void TwoBackManu(bool check, float time = 1f)
    {
        if (check)
        {
            TwoBack.Open(0f, 0f, time);
        }
        else
        {
            TwoBack.Close(0f, 0f, time);
        }
    }

    public void RewardPanelOC()
    {
        if(RewardPanel.CheckOpenClose(0f, 300f, 0.5f))
        {
            BattleOut();
        }
    }

    public void CardRewardPanelOC()
    {
        //CardRewardPanel.CheckOpenClose(0f, 0f, 0.2f);
    }

    public void AlliesOpen()
    {
        if (AlliesPanel.IsOn)
        {
            AlliesPanel.Close(600f, 0f, 0.4f);
            ButtonUp(2);
        }
        else
        {
            //alliesPanel.Set(PlayerManager.Instance.fStructures);
            AlliesPanel.Open(600f, 0f, 0.4f);
            ButtonDown(2);
        }
    }

    public void AlliesClose()
    {
        if (AlliesPanel.IsOn)
        {
            AlliesPanel.Close(600f, 0f, 0.4f);
            ButtonUp(2);
        }
    }

    public UIBasic[] UpButtons;

    public void ButtonDown(int index)
    {
        UpButtons[index].Move(0f, -20f, 0.3f);
    }
    public void ButtonUp(int index)
    {
        UpButtons[index].Move(0f, 0f, 0.3f);
    }


    public void RelicsInvenOpen()
    {
        if (RelicsInvenPanel.IsOn)
        {
            RelicsInvenPanel.Close(-600f, 0f, 0.4f);
            ButtonUp(0);
        }
        else
        {
            RelicsInvenPanel.Open(-600f, 0f, 0.4f);
            //RelicsManager.Instance.SetOutline(false);
            ButtonDown(0);
        }
    }
    public void RelicsInvenOpenOnly ()
    {
        RelicsInvenPanel.Open(-600f, 0f, 0.4f);
        //RelicsManager.Instance.SetOutline(false);
        ButtonDown(0);
    }
    public void RelicsInvenClose()
    {
        if (RelicsInvenPanel.IsOn)
        {
            RelicsInvenPanel.Close(-600f, 0f, 0.4f);
            ButtonUp(0);
        }
    }

    public void ElementOpen()
    {
        if (ElementPanel.IsOn)
        {
            ElementPanel.Close(400f, 0f, 0.4f);
        }
        else
        {
            ElementPanel.Open(400f, 0f, 0.4f);
        }
    }

    
    public void SettingsOpen()
    {
        LoadOutManager.Instance.enterM.SettingOn();
    }


    public void EventOC()
    {
        if(EventPanel.CheckOpenClose(0, 150f, 1f))
        {
            PresentBoard = IngameBoard.eventPanel;
        }
        else
        {
            PresentBoard = IngameBoard.Battle;
        }
    }
    public void EventOpen()
    {
        EventPanel.Open(0, 0f, 1f);
        PresentBoard = IngameBoard.eventPanel;
    }
    public void EventClose()
    {
        EventPanel.Close(0, 0f, 1f);
        PresentBoard = IngameBoard.Battle;
    }

    public void ZeroBackFade(float endValue, bool check, float time)
    {
        ZeroBack.FadeOnOff(endValue, check, time);
    }

    public void FrontFadeOnOff(float endValue, bool check, float time)
    {
        Front.FadeOnOff(endValue, check, time);
    }
    public void BackFadeOnOff(float endValue, bool check, float time)
    {
        Back.FadeOnOff(endValue, check, time);
    }

    


    public void FrontBFade(bool check, float time)
    {
        if (check)
        {
            FrontB.FadeUp(0f, true, time);
        }
        else
        {
            FrontB.FadeUp(7f, false, time);
        }
    }


    public bool Check()
    {
        if (Front.gameObject.activeInHierarchy)
        {
            return true;
        }
        return false;
    }

    public void RelicsOpen()
    {
        if (!Relics.IsOn)
        {
            Relics.Open(193f, 0f, 1f, Ease.OutCirc, false);
        }
    }
    public void RelicsClose()
    {
        if (Relics.IsOn)
        {
            Relics.Close(193f, 0f, 1f, false);
        }
    }

    
    enum CardPanelType { none, battleDeck, Grave, Origin}
    CardPanelType cardPanelType;

    public void CardPanelOff()
    {
        cardPanelType = CardPanelType.none;
        cardPanel.SetOff();
        DeckPanel.Close(0f, 0f, 0.2f);
    }

    public void ShowBattleDeck()
    {
        if (cardPanelType == CardPanelType.none)
        {
            cardPanelType = CardPanelType.battleDeck;
            cardPanel.SetUp(CardManager.Instance.Deck);
            cardPanel.AddSetup(ClickType.None);
            DeckPanel.Open(0f, 0f, 0.2f);
        }
        else if (cardPanelType == CardPanelType.battleDeck)
        {
            CardPanelOff();
        }
        else
        {
            cardPanelType = CardPanelType.battleDeck;
            cardPanel.SetOff();
            cardPanel.SetUp(CardManager.Instance.Deck);
        }
    }
    public void ShowGraveyard()
    {
        if (cardPanelType == CardPanelType.none)
        {
            cardPanelType = CardPanelType.Grave;
            cardPanel.SetUp(CardManager.Instance.Graveyard);
            cardPanel.AddSetup(ClickType.None);
            DeckPanel.Open(0f, 0f, 0.2f);
        }
        else if (cardPanelType == CardPanelType.Grave)
        {
            CardPanelOff();
        }
        else
        {
            cardPanelType = CardPanelType.Grave;
            cardPanel.SetOff();
            cardPanel.SetUp(CardManager.Instance.Graveyard);
        }
    }
    public void ShowOriginDeck()
    {
        if (cardPanelType == CardPanelType.none)
        {
            cardPanelType = CardPanelType.Origin;
            cardPanel.SetUp(StageManager.Instance.OriginBase());
            cardPanel.AddSetup(ClickType.None);
            DeckPanel.Open(0f, 0f, 0.2f);
        }
        else if (cardPanelType == CardPanelType.Origin)
        {
            CardPanelOff();
        }
        else
        {
            cardPanelType = CardPanelType.Origin;
            //cardPanel.SetOff();
            cardPanel.SetUp(StageManager.Instance.OriginBase());
        }
    }

    bool isBattleManuDeckOn;
    public void ShowBattleMenuDeck(AddType add, DeleteType delete)
    {
        isBattleManuDeckOn = true;
        cardManuPanel.SetUp(CardManager.Instance.Deck, ClickType.BattleAdd);
        cardManuPanel.AddSetup(add, delete);
        ReinforcePanel.Open(0f, 0f, 0f);

        reinPanelBackOption.SetActive(false);
    }
    public void CloseBattleMenuDeck()
    {
        if (isBattleManuDeckOn)
        {
            isBattleManuDeckOn = false;
            cardManuPanel.SetOff();
            ReinforcePanel.Close(0f);
        }
    }

    public void ShowReinDeck()
    {
        cardManuPanel.SetUp(StageManager.Instance.OriginEnforceBase(), ClickType.Reinforce);
        //cardManuPanel.AddSetup(ClickType.Reinforce);
        ReinforcePanel.Open(0f, 0f, 0f);

        reinPanelBackOption.SetActive(false);
    }

    public void MerchantRemoveDeck()
    {
        if (StageManager.Instance.Moneys.MoneyCheck(StageManager.Instance.selector.DeletePrice))
        {
            cardManuPanel.SetUp(StageManager.Instance.OriginBase(), ClickType.Remove);
            cardManuPanel.AddSetup(ClickType.Remove, StageManager.Instance.selector.DeletePrice);
            ReinforcePanel.Open(0f, 0f, 0f);

            reinPanelBackOption.SetActive(true);
        }
    }

    public GameObject reinPanelBackOption;

    public void ShowRemoveDeck()
    {
        cardManuPanel.SetUp(StageManager.Instance.OriginBase(), ClickType.Remove);
        //cardManuPanel.AddSetup(ClickType.Remove);
        ReinforcePanel.Open(0f, 0f, 0f);

        reinPanelBackOption.SetActive(false);
    }

    public void ShowChangeDeck()
    {
        cardManuPanel.SetUp(StageManager.Instance.OriginBase(), ClickType.Change);
        //cardManuPanel.AddSetup(ClickType.Change);
        ReinforcePanel.Open(0f, 0f, 0f);

        reinPanelBackOption.SetActive(false);
    }


    public void DivisionPanel(int input)
    {
        switch (input)
        {
            case 0:
                cardPanel.Division(StageManager.Instance.OriginBase(), ElementType.Normal);
                break;
            case 1:
                cardPanel.Division(StageManager.Instance.OriginBase(), ElementType.Fire);
                break;
            case 2:
                cardPanel.Division(StageManager.Instance.OriginBase(), ElementType.Water);
                break;
            case 3:
                cardPanel.Division(StageManager.Instance.OriginBase(), ElementType.Wind);
                break;
            case 4:
                cardPanel.Division(StageManager.Instance.OriginBase(), ElementType.Earth);
                break;
            case 5:
                cardPanel.Division(StageManager.Instance.OriginBase(), ElementType.Lightning);
                break;
            default:
                cardPanel.ReSetup(StageManager.Instance.OriginBase());
                break;
        }
    }

    public void CloseReinDeck()
    {
        cardManuPanel.SetOff();
        ReinforcePanel.Close(0f);
    }
    



    public void AllButtonPanelOff()
    {
        MapClose();
        DeckPanel.Close(0f, 0f, 0.2f);
        ZeroBack.Close(0f, 0f, 0.5f);
    }

    public void ButtonControl()
    {
        if (PresentBoard == IngameBoard.Battle)
        {
            if (PresentUI == IngameUI.none)
            {
                return;
            }
        }
    }

    public void BattleOut()
    {
        ManaStone.Close(300f, 0f, 1f);
        GoldStone.Close(-300f, 0f, 1f);
        HeroStone.Close(-300f, 0f, 1f);
        Deck.Close(-300f, 0f, 1f);
        Grave.Close(300f, 0f, 1f);
        turnButton.Close(300f, 0f, 1f);
        EyeButton.Close(0f, 300f, 1f);

        batches.Close(-2f, 0f, 1f);
        if (TurnManager.Instance.turn == ETurn.ReadyTurn || TurnManager.Instance.turn == ETurn.ChooseTurn)
        {
            //StartButton.Close(0f, 300f, 1f);
        }
        else
        {
            //TurnButton.Close(200f, 0f, 1f);
        }
        //BattleOpenManu();
    }

    public void BattleIn()
    {
        if (PresentBoard == IngameBoard.Battle)
        {
            ManaStone.Open(300f, 0f, 1f);
            GoldStone.Open(-300f, 0f, 1f);
            HeroStone.Open(-300f, 0f, 1f);
            Deck.Open(-300f, 0f, 1f);
            Grave.Open(300f, 0f, 1f);
            turnButton.Open(300f, 0f, 1f);
            EyeButton.Open(0f, 300f, 1f);

            batches.Open(-2f, 0f, 1f);
            if (TurnManager.Instance.turn == ETurn.ReadyTurn || TurnManager.Instance.turn == ETurn.ChooseTurn)
            {
                //StartButton.Open(0f, 300f, 1f, Ease.OutBounce);
            }
            else
            {
                //TurnButton.Open(200f, 0f, 1f);
            }
            //BattleCloseManu();
        }
    }

    public void BattleOpenManu()
    {


        Hp.Open(0f, 100f, 1f);
        Floor.Open(0f, 100f, 1f);
        Level.Open(0f, 100f, 1f);
        Money.Open(0f, 100f, 1f);
        Tax.Open(0f, 100f, 1f);
        Assasin.Open(0f, 100f, 1f);
    }
    public void BattleCloseManu()
    {
        Hp.Close(0f, 100f, 1f);
        Floor.Close(0f, 100f, 1f);
        Level.Close(0f, 100f, 1f);
        Money.Close(0f, 100f, 1f);
        Tax.Close(0f, 100f, 1f);
        Assasin.Close(0f, 100f, 1f);
    }

    public void ManuOut()
    {

    }


    public void ReinforceOn()
    {
        ReinforcePanel.Open(0f, 0f, 1f);
    }

    public void CloserOC(bool check)
    {
        if (check)
        {
            blocker.SetActive(true);
        }
        else
        {
            blocker.SetActive(false);
        }
    }

}
