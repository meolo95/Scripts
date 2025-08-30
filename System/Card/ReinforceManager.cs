using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReinforceManager : MonoBehaviour
{
    public static ReinforceManager Instance;

    public GameObject eventCloser;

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

        AwakeSetup();


    }

    public void AwakeSetup()
    {
        show.AddSetup(ClickType.None);

        foreach (var card in cards)
        {
            selectedCards.Enqueue(card);
        }
    }


    public UIBasic reinforcePanel;

    public ShowCards reinforceCards;

    //public CardUI before;
    //public CardUI after;

    public UIBasic removePanel;
    //public CardUI selectedRemover;
    public ShowCards removedCards;


    int tempPrice;
    public void SetupRemove(Property card, int price = 0)
    {
        tempPrice = price;
        removePanel.Open(0f, 0f, 0f);
        removedCards.GetCardIndex(0).SetUp(card);
        removedCards.AddSetup(ClickType.None);
        selectedProperty = card;
    }

    public void SetupRein(CardUI cardUI)
    {
        Property card = cardUI.property;

        reinforcePanel.Open(0f, 0f, 0f);
        reinforceCards.GetCardIndex(0).SetUp(card);
        Property temp = card.CloneProperty();
        temp.Reinforce(1);
        selectedProperty = card;
        reinforceCards.GetCardIndex(1).SetUp(temp);
        reinforceCards.AddSetup(ClickType.None);
    }

    public void Setoff()
    {
        selectedProperty = null;
        reinforcePanel.Close(0f, 0f, 0f);
        removePanel.Close(0f, 0f, 0f);
    }

    Property selectedProperty;

    //public CardUI selectedCard;

    public CardUI[] cards => show.GetComponents<CardUI>();

    public ShowCards show;

    public Queue<CardUI> selectedCards = new Queue<CardUI>();

    public List<CardUI> OnCards = new List<CardUI>();

    public List<Vector3> Poss = new List<Vector3>();

    Sequence sequence;

    CardUI DequeueCard()
    {
        CardUI card = selectedCards.Dequeue();
        OnCards.Add(card);
        return card;
    }

    void EnqueueCard(CardUI card)
    {
        OnCards.Remove(card);
        selectedCards.Enqueue(card);
    }

    void EventClosed(bool check)
    {
        eventCloser.SetActive(check);
    }

    public void CardReinforceSequence(CardUI tempCard)
    {
        Sequence tempSequence = DOTween.Sequence();


        tempSequence.AppendCallback(() => tempCard.render.Move(CameraOrt.Instance.ResolutionConverter(Utils.RandomRectPos(0f, 0f)), 0f));
        if (OnCards.IndexOf(tempCard) != 0)
        {
            tempSequence.AppendCallback(() => tempCard.render.Move(CameraOrt.Instance.ResolutionConverter(Utils.RandomRectPos(600f, 300f)), 0.5f));
        }
        tempSequence.AppendCallback(() => EventManager.Instance.effect.ReinforceShake());
        tempSequence.AppendInterval(1f);
        tempSequence.AppendCallback(() => tempCard.render.OpenScale(0.5f));
        tempSequence.AppendInterval(1f);
        //tempSequence.AppendCallback(() => tempCard.render.CardReinforce());
        //tempSequence.AppendInterval(1f);
        tempSequence.AppendCallback(() => tempCard.render.CloseScaleTrail(0.5f));
        //tempSequence.AppendCallback(() => EventClose(false));

        tempSequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("UITrail", tempCard.render.rect.position, CameraOrt.Instance.ResolutionConverter(new Vector3(920f + 960f, 510f + 540f, 0f)), 1f));
        tempSequence.AppendInterval(1f);
        tempSequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("UISparkle", CameraOrt.Instance.ResolutionConverter(new Vector3(920f + 950f, 510f + 530f, 0f)), 1f));

        tempSequence.AppendInterval(0.5f);
        tempSequence.AppendCallback(() => EnqueueCard(tempCard));
    }

    public void CardRemoveSequence(CardUI tempCard)
    {
        Sequence tempSequence = DOTween.Sequence();

        tempSequence.AppendCallback(() => tempCard.render.Move(CameraOrt.Instance.ResolutionConverter(Utils.RandomRectPos(0f, 0f)), 0f));

        if (OnCards.IndexOf(tempCard) != 0)
        {
            tempSequence.AppendCallback(() => tempCard.render.Move(CameraOrt.Instance.ResolutionConverter(Utils.RandomRectPos(600f, 300f)), 0.5f));
        }
        tempSequence.AppendCallback(() => tempCard.render.OpenScale(0.5f));
        tempSequence.AppendInterval(1f);
        tempSequence.AppendCallback(() => tempCard.render.CardRemove(0.5f));
        //tempSequence.AppendCallback(() => EventClose(false));
        tempSequence.AppendInterval(0.75f);
        tempSequence.AppendCallback(() => tempCard.render.CloseScale(0.5f));
        tempSequence.AppendInterval(0.5f);
        tempSequence.AppendCallback(() => EnqueueCard(tempCard));
        
    }

    public void CardChangeSequence(CardUI tempCard, Property TempProperty)
    {
        Sequence tempSequence = DOTween.Sequence();

        tempSequence.AppendCallback(() => tempCard.render.Move(CameraOrt.Instance.ResolutionConverter(Utils.RandomRectPos(0f, 0f)), 0f));

        if (OnCards.IndexOf(tempCard) != 0)
        {
            tempSequence.AppendCallback(() => tempCard.render.Move(CameraOrt.Instance.ResolutionConverter(Utils.RandomRectPos(600f, 300f)), 0.5f));
        }
        tempSequence.AppendCallback(() => tempCard.render.OpenScale(0.5f));
        tempSequence.AppendInterval(1f);
        tempSequence.AppendCallback(() => tempCard.render.CardChange());
        tempSequence.AppendInterval(0.25f);
        tempSequence.AppendCallback(() => tempCard.SetUp(TempProperty));
        tempSequence.AppendInterval(1f);
        tempSequence.AppendCallback(() => tempCard.render.CloseScaleTrail(0.5f));
        //tempSequence.AppendCallback(() => EventClose(false));

        tempSequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("UITrail", tempCard.render.rect.position, CameraOrt.Instance.ResolutionConverter(new Vector3(920f + 960f, 510f + 540f, 0f)), 1f));
        tempSequence.AppendInterval(1f);
        tempSequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("UISparkle", CameraOrt.Instance.ResolutionConverter(new Vector3(920f + 950f, 510f + 530f, 0f)), 1f));

        tempSequence.AppendCallback(() => EnqueueCard(tempCard));
        
    }

    public void CardAddSequence(CardUI tempCard)
    {

        Sequence tempSequence = DOTween.Sequence();
        tempSequence.AppendCallback(() => tempCard.render.Move(CameraOrt.Instance.ResolutionConverter(Utils.RandomRectPos(0f, 0f)), 0f));

        if (OnCards.IndexOf(tempCard) != 0)
        {
            tempSequence.AppendCallback(() => tempCard.render.Move(CameraOrt.Instance.ResolutionConverter(Utils.RandomRectPos(600f, 300f)), 0.5f));
        }

        tempSequence.AppendCallback(() => tempCard.render.OpenScale(0.5f));
        tempSequence.AppendInterval(1f);
        tempSequence.AppendCallback(() => tempCard.render.CloseScaleTrail(0.5f));
        //tempSequence.AppendCallback(() => EventClose(false));

        tempSequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("UITrail", tempCard.render.rect.position, CameraOrt.Instance.ResolutionConverter(new Vector3(920f + 960f, 510f + 540f, 0f)), 1f));
        tempSequence.AppendInterval(1f);
        tempSequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("UISparkle", CameraOrt.Instance.ResolutionConverter(new Vector3(920f + 950f, 510f + 530f, 0f)), 1f));

        tempSequence.AppendCallback(() => EnqueueCard(tempCard));
    }



    public void CardReinforce()
    {
        IngameUIManager.Instance.CloseReinDeck();


        CardUI tempCard = DequeueCard();

        tempCard.SetUp(selectedProperty, false);
        tempCard.Reinforce();

        //EventClose(true);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => CardReinforceSequence(tempCard), 0.5f);
        

        reinforcePanel.Close(0f);
    }
    public void CardReinforce(Property property)
    {
        //IngameUIManager.Instance.CloseReinDeck();

        selectedProperty = property;
        CardUI tempCard = DequeueCard();

        tempCard.SetUp(selectedProperty, false);
        tempCard.Reinforce();

        //EventClose(true);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => CardReinforceSequence(tempCard), 0.5f);


        reinforcePanel.Close(0f);
    }

    public bool isPriced;

    public void CardRemove()
    {
        IngameUIManager.Instance.CloseReinDeck();

        CardUI tempCard = DequeueCard();


        tempCard.SetUp(selectedProperty, false, false);
        tempCard.RemoveCard();

        //EventClose(true);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => CardRemoveSequence(tempCard), 0.5f);


        removePanel.Close(0f);

        if (isPriced)
        {
            StageManager.Instance.Moneys.MoneySet(-tempPrice);
            StageManager.Instance.selector.DeleteIncrease();
        }
    }

    public void CardRemove(Property property)
    {
        selectedProperty = property;
        IngameUIManager.Instance.CloseReinDeck();

        CardUI tempCard = DequeueCard();


        tempCard.SetUp(selectedProperty, false, false);
        tempCard.RemoveCard();

        //EventClose(true);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => CardRemoveSequence(tempCard), 0.5f);


        reinforcePanel.Close(0f);


    }

    public void CardChange(Property property)
    {
        selectedProperty = property;
        IngameUIManager.Instance.CloseReinDeck();

        CardUI tempCard = DequeueCard();
        tempCard.SetUp(selectedProperty, false);
        Property tempProperty = tempCard.ChangeCard();



        //EventClose(true);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => CardChangeSequence(tempCard, tempProperty), 0.5f);


        reinforcePanel.Close(0f);
    }


    public void AddCard(Property property)
    {
        selectedProperty = property;
        StageManager.Instance.AddOrigin(selectedProperty);

        CardUI tempCard = DequeueCard();
        tempCard.SetUp(selectedProperty, false);

        //EventClose(true);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => CardAddSequence(tempCard), 0.5f);
    }


}
