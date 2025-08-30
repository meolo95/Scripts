using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using DG.Tweening;
using Unity.Burst.Intrinsics;
using Unity.Collections.LowLevel.Unsafe;





public class CardManager : MonoBehaviour
{
    public static CardManager Instance = null;

    private PropertySO _propertySO;
    public PropertySO propertySO => _propertySO ??= AddressableManager.Instance.GetCached<PropertySO>("PropertySO");


    public GameObject cards;

    [SerializeField] LineRenderer line;
    [SerializeField] LineDraw linedraw;




    public Trs origin = new Trs(new Vector3(-8f, -4f, 1f), new Vector3(1.3f, 1.3f, 1.3f), Quaternion.identity);
    public Trs grave = new Trs(new Vector3(8f, -4f, 1f), new Vector3(0.3f, 0.3f, 1f), Quaternion.Euler(0f, 0f, 180f));
    public Trs deck = new Trs(new Vector3(-8f, -4f, 1f), new Vector3(0.3f, 0.3f, 1f), Quaternion.Euler(0f, 0f, 180f));
    public Trs createTrs = new Trs(new Vector3(0f, 0f, 1f), new Vector3(1f, 1f, 1f), Quaternion.identity);
    public Trs useTrs = new Trs(new Vector3(-7.5f, 0f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity);
    public Trs attackCardPos = new Trs(new Vector3(0f, -3.5f, 1f), new Vector3(1f, 1f, 1f) * 1.2f, Quaternion.identity);


    public List<CardStructure> Hand { get; private set; }
    public List<Property> Deck;
    public List<Property> Graveyard;

    public List<CardObject> HandObject { get; private set; }


    public CardSelectPanel selector;

    public CardCellManu cardCell = new CardCellManu();


    //public int order = 0;

    [SerializeField] BoxCollider2D handArea;


    IDraw draw;
    IPlay play;
    IAbandon abandon;
    ICreate create;
    ICreate createToGrave;
    ICreate createToDeck;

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
        HandObject = new List<CardObject>();
        Hand = new List<CardStructure>();
        Deck = new List<Property>();
        Graveyard = new List<Property>();
        draw = new DrawToHand();
        play = new PlayToGrave();
        abandon = new BasicAbandon();
        create = new CardCreate();
        createToGrave = new CardCreateToGrave();
        createToDeck = new CardCreateToDeck();

        //linedraw = new LineDraw(line, Vector3.up);
        queue.Setup();



        for (int i = 1; i < 11; i++)
        {
            handPos[i] = new List<Trs>[i + 1];
            clickPos[i] = new List<Trs>[i + 1];
            for (int j = 0; j < i + 1; j++)
            {
                handPos[i][j] = RoundTrs(i, j);

                clickPos[i][j] = ClickTrs(i, j);
            }
        }

    }


    private void Update()
    {

        DetectCardArea();

        if (isDrag)
        {
            Drag();
        }
        else
        {
            if (OnCard == null)
            {
                //Alignment(0);
            }
        }

        if (Input.GetMouseButton(1) && TurnManager.Instance.turn == ETurn.Myturn)
        {
            if (isDrag)
            {
                AudioManager.Instance.Stop("CardHandle", true);
                TargetMouseExit();
                isDrag = false;
                SelectCard.OpInvoke(0f, true);
                linedraw.SetActive(false);
                if (SelectCard.type == Type.Spell)
                {


                    //SelectCard.SpellCellOut();
                    cardCell.SpellCellOut(SelectCard);

                    isSpellCard = false;
                }
                //SelectCard.RangeCellOut();

                cardCell.RangeCellOut(SelectCard);

                SelectCard = null;
                Alignment();
            }
        }
    }




    int Order = 1;

    public int order()
    {
        Order++;
        return Order * 20;
    }

    public void CreateCard(Property property)
    {
        CardStructure card = create.CreatedCard(this, property);
        ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
    }
    public void CreateCardToDeck(Property property)
    {
        CardStructure card = createToDeck.CreatedCard(this, property);
    }
    public void CreateCardToGrave(Property property)
    {
        CardStructure card = createToGrave.CreatedCard(this, property);
    }

    public CardStructure GetHand(int index = -1)
    {
        if (Hand.Count == 0)
        {
            return null;
        }

        if (index == -1)
        {
            index = Utils.GetRandomIndex(0, Hand.Count);
        }
        CardStructure temp = Hand[index];
        return temp;
    }


    public void SetObjectIndex(CardStructure card)
    {
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() =>
        {
            int existingIndex = HandObject.IndexOf(card.obj);

            if (existingIndex != -1)
            {
                Debug.Log($"[중복 감지] 이미 존재: 인덱스 = {existingIndex}, Number {card.property.CardNumber}");
            }


            HandObject.Add(card.obj);


        }, 0.1f);
        //Alignment(0);
    }
    public void DeleteObjectIndex(CardStructure card)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() =>
        {
            HandObject.Remove(card.obj);
        });
        //Alignment(0);
    }


    public void DeleteHand(Property property)
    {
        if (Hand.Count != 0)
        {

            foreach (var card in Hand)
            {
                if (card.property == property)
                {
                    Hand.Remove(card);
                    //ActionQueueManager.Instance.EnqueueVoidAction(() => HandObject.Remove(card.obj));
                    DeleteObjectIndex(card);
                    GoToExtinctionMove(card);
                    Alignment();
                    ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
                    break;
                }
            }
        }
    }

    public int DeleteHandAll(Property property)
    {
        int count = 0;
        List<CardStructure> temp = new List<CardStructure>();
        if (Hand.Count != 0)
        {

            foreach (var card in Hand)
            {
                if (card.property.cardNumber == property.cardNumber)
                {
                    count++;
                    temp.Add(card);
                }
            }

            foreach (var card in temp)
            {
                Hand.Remove(card);
                //ActionQueueManager.Instance.EnqueueVoidAction(() => HandObject.Remove(card.obj));
                DeleteObjectIndex(card);
                //ActionQueueManager.Instance.EnqueueVoidAction(() => GoToExtinction(card));
                GoToExtinctionMove(card);
                Alignment();
                ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
            }
        }
        return count;
    }


    public void DeleteHand(CardStructure card)
    {
        if (Hand.Count != 0)
        {

            Hand.Remove(card);
            //ActionQueueManager.Instance.EnqueueVoidAction(() => HandObject.Remove(card.obj));
            DeleteObjectIndex(card);
            GoToExtinctionMove(card);
            Alignment();
            ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment()); ;
        }
    }

    public void DeleteRandomHand()
    {
        if (Hand.Count != 0)
        {

            int index = Utils.GetRandomIndex(0, Hand.Count);
            CardStructure temp = Hand[index];
            Hand.Remove(temp);
            //ActionQueueManager.Instance.EnqueueVoidAction(() => HandObject.Remove(temp.obj));
            DeleteObjectIndex(temp);
            GoToExtinctionMove(temp);
            Alignment();
            ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
        }
    }
    public void DeleteAllHand()
    {
        List<CardStructure> tempList = new List<CardStructure>();
        foreach (var card in Hand)
        {
            tempList.Add(card);
        }
        foreach (var temp in tempList)
        {
            Hand.Remove(temp);
            //ActionQueueManager.Instance.EnqueueVoidAction(() => HandObject.Remove(temp.obj));
            DeleteObjectIndex(temp);
            GoToExtinctionMove(temp);
            Alignment();
            ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
        }

    }

    public void DeleteDeck(Property property)
    {
        Deck.Remove(property);
    }
    public void DeleteGrave(Property property)
    {
        Graveyard.Remove(property);
    }



    public void DrawCards(int input)
    {
        for (int i = 0; i < input; i++)
        {
            if (Deck.Count != 0)
            {
                draw.Draw(this, Deck[0]);
                Alignment();
                ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
            }
            else if (Deck.Count == 0)
            {
                if (Graveyard.Count != 0)
                {
                    ReShuffle();
                    draw.Draw(this, Deck[0]);
                    Alignment();
                    ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
                }
                else
                {
                    Debug.Log("NoDeck");
                }
            }
        }
    }

    public void Draw()
    {
        for (int i = 0; i < 5; i++)
        {
            if (Deck.Count != 0)
            {
                draw.Draw(this, Deck[0]);
                Alignment();
                ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
            }
            else if (Deck.Count == 0)
            {
                if (Graveyard.Count != 0)
                {
                    ReShuffle();
                    draw.Draw(this, Deck[0]);
                    Alignment();
                    ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
                }
                else
                {
                    Debug.Log("NoDeck");
                }
            }
        }

    }

    public void Abandon(int input)
    {
        if (Hand.Count == 0)
        {
            return;
        }

        if (input == -1)
        {
            input = Utils.GetRandomIndex(0, Hand.Count);
        }

        if (input > Hand.Count - 1)
        {
            input = Hand.Count - 1;
        }
        abandon.Abandon(this, Hand[input], Hand[input].property, true);
    }

    public int AbandonAll(bool isCarded = false)
    {
        int count = Hand.Count;
        while (Hand.Count > 0)
        {
            abandon.Abandon(this, Hand[0], Hand[0].property, isCarded);
        }
        return count;
    }




    public void ReShuffle()
    {
        Debug.Log("Shuffle");

        int count = Graveyard.Count;
        if (Graveyard.Count > 7)
        {
            count = 7;
        }
        for (int i = 0; i < count; i++)
        {
            ActionQueueManager.Instance.EnqueueVoidAction(() =>
        UIEffectManager.Instance.VFXPull
        ("CardTrail",
        CameraOrt.Instance.ResolutionConverter(new Vector3(920f + 960f, -510f + 540f, 0f)),
        CameraOrt.Instance.ResolutionConverter(new Vector3(-920f + 960f, -510f + 540f, 0f)),
        0.5f));

            ActionQueueManager.Instance.EnqueueEmpty(0.05f);
        }
        ActionQueueManager.Instance.EnqueueEmpty(0.4f);

        foreach (var property in Graveyard)
        {
            Deck.Add(property);
        }
        Graveyard.Clear();

        for (int i = 0; i < Deck.Count; i++)
        {
            int rand = UnityEngine.Random.Range(0, Deck.Count);
            Property temp = Deck[rand];
            Deck[rand] = Deck[i];
            Deck[i] = temp;
        }
    }

    public void Shuffle(List<Property> originDeck)
    {
        foreach (var property in originDeck)
        {
            Property clone = Instantiate(property);
            Deck.Add(clone);
        }

        for (int i = 0; i < Deck.Count; i++)
        {
            int rand = UnityEngine.Random.Range(0, Deck.Count);
            Property temp = Deck[rand];
            Deck[rand] = Deck[i];
            Deck[i] = temp;
        }
    }

    public void Shuffle()
    {
        for (int i = 0; i < Deck.Count; i++)
        {
            int rand = UnityEngine.Random.Range(0, Deck.Count);
            Property temp = Deck[rand];
            Deck[rand] = Deck[i];
            Deck[i] = temp;
        }
    }






    public Property popCard(Property property)
    {
        Deck.Remove(property);
        return property;
    }


    CardObjQueue queue = new CardObjQueue();


    public void GoToUsePos(CardStructure cardStructure, float time)
    {
        DeleteObjectIndex(cardStructure);

        queue.Enqueue(cardStructure, time);

        cardStructure.obj.SetEnable(false);
    }


    public void DequeueCard(float time)
    {
        queue.Dequeue(time);
    }


    public void GoToGrave(CardStructure cardStructure, float time)
    {
        //cardStructure.obj.SetQueueable(false);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() =>
        {

            AudioManager.Instance.Play("CardDrawing");
            cardStructure.OpInvoke(0f, false);
            cardStructure.obj.move.MoveLinear(grave, 2f, 0.7f);
            cardStructure.UseInvoke(0.7f);

        }, time);
    }

    public void GoToDeck(CardStructure cardStructure, float time)
    {
        //cardStructure.obj.SetQueueable(false);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() =>
        {

            cardStructure.OpInvoke(0f, false);
            cardStructure.obj.move.MoveLinear(deck, 2f, 0.7f);
            cardStructure.UseInvoke(0.7f);

        }, time);
    }
    Trs dissolvePos = new Trs(new Vector3(-6f, 0f, 1f), new Vector3(1.5f, 1.5f, 5f), Quaternion.identity);

    public void GoToExtinction(CardStructure cardStructure)
    {
        //cardStructure.obj.SetQueueable(false);
        ActionQueueManager.Instance.EnqueueVoidAction(() =>
        {
            cardStructure.OpInvoke(0f, false);
            cardStructure.Fade(0.8f, 0.5f, cardStructure);
            cardStructure.UseInvoke(1f);
        });

        GlobalEventManager.Instance.OnCardExtinct();
    }

    public void GoToExtinctionMove(CardStructure cardStructure)
    {
        //cardStructure.obj.SetQueueable(false);
        cardStructure.OpInvoke(0f, false);
        ActionQueueManager.Instance.EnqueueVoidAction(() =>
        {

            Sequence sequence = DOTween.Sequence();
            //cardStructure.opum = Opum.Non;
            //cardStructure.OpInvoke(0f, false);
            //cardStructure.move.BasicMove(createTrs, 0.5f);
            //cardStructure.obj.move.BasicMove(dissolvePos, 0.6f);
            sequence.AppendCallback(() => Poping(cardStructure.gameObject, 0.7f));
            sequence.AppendInterval(1f);
            sequence.AppendCallback(() => cardStructure.Fade(0.8f, 0.5f, cardStructure));
            cardStructure.UseInvoke(2f);

        });
        GlobalEventManager.Instance.OnCardExtinct();

        //cardStructure.SetOff();
    }

    public void BattleEndCards()
    {
        selector.DeActive();
        AbandonAll();
        Deck.Clear();
        Hand.Clear();
        Graveyard.Clear();

        ActionQueueManager.Instance.EnqueueVoidAction(() =>
        {
            Debug.Log($"HandObj : {HandObject.Count}");
            HandObject.Clear();

        });


    }

    public void SelectorOff()
    {
        selector.DeActive();
    }

    public void Poping(GameObject obj, float time = 0.25f)
    {
        obj.transform.DOMove(Utils.RandomPos(4, 3, 1, 1), time).SetEase(Ease.OutExpo);
        obj.transform.DOScale(new Vector3(1.4f, 1.4f, 1.4f), time).SetEase(Ease.OutExpo);
    }

    public Trs CardPos(CardStructure card)
    {
        int index = Hand.IndexOf(card);
        return handPos[Hand.Count][index + 1][index];
    }



    List<Trs>[][] handPos = new List<Trs>[11][];

    List<Trs>[][] clickPos = new List<Trs>[11][];


    void Alignment()
    {
        ExAlignment(SelectCard);
        return;

        if (isDrag)
        {
            ExAlignment(SelectCard);
        }
        else
        {


            for (int i = 0; i < HandObject.Count; i++)
            {
                HandObject[i].originTrs = handPos[HandObject.Count][0][i];
                if (!HandObject[i].QueueCehck())
                {
                    continue;
                }
                if (HandObject[i] == OnCard)
                {
                }
                else
                {
                    HandObject[i].move.BasicMove(HandObject[i].originTrs, 0.7f);
                }

            }
        }
    }

    void ExAlignment(CardStructure card)
    {
        int exception;

        if (card == null)
        {
            exception = 0;
        }
        else
        {
            exception = HandObject.IndexOf(card.obj) + 1;
        }

        if (isDrag)
        {
            if (exception == 0)
            {
                for (int i = 0; i < HandObject.Count; i++)
                {
                    HandObject[i].originTrs = handPos[HandObject.Count][exception][i];
                    if (!HandObject[i].QueueCehck())
                    {
                        continue;
                    }
                    if (HandObject[i] == OnCard)
                    {
                        HandObject[i].move.BasicMove(HandObject[i].originTrs, 0.1f);
                    }
                    else
                    {
                        HandObject[i].move.BasicMove(HandObject[i].originTrs, 0.7f);
                    }
                }
            }
            else
            {
                for (int i = 0; i < HandObject.Count; i++)
                {
                    HandObject[i].originTrs = clickPos[HandObject.Count][exception][i];
                    if (!HandObject[i].QueueCehck())
                    {
                        continue;
                    }
                    if (HandObject[i] == OnCard)
                    {
                        HandObject[i].move.BasicMove(HandObject[i].originTrs, 0.1f);
                    }
                    else
                    {
                        HandObject[i].move.BasicMove(HandObject[i].originTrs, 0.7f);
                    }
                }
            }





        }
        else
        {


            if (exception == 0)
            {
                int validCount = 0;
                for (int i = 0; i < HandObject.Count; i++)
                {
                    if (HandObject[i].QueueCehck())
                    {
                        validCount++;
                    }
                }

                int validIndex = 0;
                for (int i = 0; i < HandObject.Count; i++)
                {
                    if (!HandObject[i].QueueCehck())
                    {
                        continue;
                    }

                    HandObject[i].originTrs = handPos[validCount][0][validIndex];

                    if (HandObject[i] == OnCard)
                    {
                        HandObject[i].move.BasicMove(HandObject[i].originTrs, 0.1f);
                    }
                    else
                    {
                        HandObject[i].move.BasicMove(HandObject[i].originTrs, 0.7f);
                    }

                    validIndex++;
                }
            }
            else
            {
                int cursorIndex = exception - 1;
                int validCount = 0;
                int validException = -1;

                for (int i = 0; i < HandObject.Count; i++)
                {
                    if (!HandObject[i].QueueCehck())
                        continue;

                    if (i == cursorIndex)
                        validException = validCount;

                    validCount++;
                }



                int validIndex = 0;
                for (int i = 0; i < HandObject.Count; i++)
                {
                    if (!HandObject[i].QueueCehck())
                    {
                        continue;
                    }

                    HandObject[i].originTrs = handPos[validCount][validException + 1][validIndex];

                    if (HandObject[i] == OnCard)
                    {
                        HandObject[i].move.BasicMove(HandObject[i].originTrs, 0.1f);
                    }
                    else
                    {
                        HandObject[i].move.BasicMove(HandObject[i].originTrs, 0.7f);
                    }

                    validIndex++;
                }
            }
        }
    }

    List<Trs> RoundTrs(int count, int exception)
    {
        List<Trs> handpos = new List<Trs>();

        if (exception == 0)
        {
            var scale = origin.scl;
            float xInterval = (float)count * 0.7f;

            Vector3 Left = new Vector3(-xInterval, -5.5f, 20f);
            Vector3 Right = new Vector3(xInterval, -5.5f, 20f);


            float[] interval = new float[count];




            for (int i = 0; i < count; i++)
            {
                interval[i] = (float)(i + 1) / (float)(count + 1);
                var targetPos = Vector3.Lerp(Left, Right, interval[i]);


                float curve = Mathf.Sqrt(Mathf.Pow(-0.5f, 2) - Mathf.Pow(interval[i] - 0.5f, 2));
                targetPos.y += curve;
                var targetRot = Quaternion.Slerp(Quaternion.Euler(0, 0, 15f), Quaternion.Euler(0, 0, -15f), interval[i]);
                handpos.Add(new Trs(targetPos, scale, targetRot));
                Left.z--;
                Right.z--;
            }


            return handpos;
        }
        else
        {
            int Lcount = exception - 1;
            int Rcount = count - exception;
            var scale = origin.scl;


            float xInterval = (float)count * 1.4f;
            float xLInterval = (float)(Lcount) / (float)count * xInterval;
            float xRInterval = (float)(Rcount) / (float)count * xInterval;

            Vector3 Left = new Vector3((-xInterval / 2), -4.4f, 20f);
            Vector3 Right = new Vector3(xInterval / 2, -4.4f, 20f);

            Vector3 LeftL = new Vector3(-xInterval / 2 - 0.2f, -4.4f, 20f);
            Vector3 LeftR = new Vector3((-xInterval / 2 + xLInterval - 1.5f), -4.4f, 20f);


            Vector3 RightL = new Vector3((xInterval / 2 - xRInterval + 2f), -4.4f, 20f);
            Vector3 RightR = new Vector3((xInterval / 2 + 0.2f), -4.4f, 20f);

            float[] interval = new float[count];
            float[] Linterval = new float[Lcount];
            float[] Rinterval = new float[Rcount];

            Vector3[] targetPos = new Vector3[count];
            for (int i = 0; i < Lcount; i++)
            {
                Linterval[i] = (float)(i + 1) / (float)(Lcount + 1);
                targetPos[i] = Vector3.Lerp(LeftL, LeftR, Linterval[i]);
            }

            for (int i = 0; i < Rcount; i++)
            {
                Rinterval[i] = (float)(i + 1) / (float)(Rcount + 1);
                targetPos[i + Lcount + 1] = Vector3.Lerp(RightL, RightR, Rinterval[i]);
            }

            for (int i = 0; i < count; i++)
            {
                interval[i] = (float)(i + 1) / (float)(count + 1);
                float curve = Mathf.Sqrt(Mathf.Pow(-0.5f, 2) - Mathf.Pow(interval[i] - 0.5f, 2));
                Quaternion targetRot;
                if (i == exception - 1)
                {
                    targetPos[i] = Vector3.Lerp(Left, Right, interval[i]);
                    targetPos[i].y = -3f;
                    targetPos[i].z = -5f;
                    targetRot = Quaternion.identity;
                    handpos.Add(new Trs(targetPos[i], scale * 1.8f, targetRot));
                }
                else
                {
                    targetPos[i].y += curve;
                    targetRot = Quaternion.Slerp(Quaternion.Euler(0, 0, 15f), Quaternion.Euler(0, 0, -15f), interval[i]);
                    handpos.Add(new Trs(targetPos[i], scale, targetRot));
                }



                LeftL.z--;
                LeftR.z--;
                RightR.z--;
                RightL.z--;
            }
            return handpos;

        }


    }

    List<Trs> ClickTrs(int count, int exception)
    {
        if (exception == 0)
        {
            return null;
        }

        List<Trs> handpos = new List<Trs>();

        int Lcount = exception - 1;
        int Rcount = count - exception;
        var scale = origin.scl;


        float xInterval = (float)count * 1.4f;
        float xLInterval = (float)(Lcount) / (float)count * xInterval;
        float xRInterval = (float)(Rcount) / (float)count * xInterval;

        Vector3 Left = new Vector3((-xInterval / 2), -6.4f, 20f);
        Vector3 Right = new Vector3(xInterval / 2, -6.4f, 20f);

        Vector3 LeftL = new Vector3(-xInterval / 2 - 0.2f, -6.4f, 20f);
        Vector3 LeftR = new Vector3((-xInterval / 2 + xLInterval - 1.5f), -6.4f, 20f);


        Vector3 RightL = new Vector3((xInterval / 2 - xRInterval + 2f), -6.4f, 20f);
        Vector3 RightR = new Vector3((xInterval / 2 + 0.2f), -6.4f, 20f);

        float[] interval = new float[count];
        float[] Linterval = new float[Lcount];
        float[] Rinterval = new float[Rcount];

        Vector3[] targetPos = new Vector3[count];
        for (int i = 0; i < Lcount; i++)
        {
            Linterval[i] = (float)(i + 1) / (float)(Lcount + 1);
            targetPos[i] = Vector3.Lerp(LeftL, LeftR, Linterval[i]);
        }

        for (int i = 0; i < Rcount; i++)
        {
            Rinterval[i] = (float)(i + 1) / (float)(Rcount + 1);
            targetPos[i + Lcount + 1] = Vector3.Lerp(RightL, RightR, Rinterval[i]);
        }

        for (int i = 0; i < count; i++)
        {
            interval[i] = (float)(i + 1) / (float)(count + 1);
            float curve = Mathf.Sqrt(Mathf.Pow(-0.5f, 2) - Mathf.Pow(interval[i] - 0.5f, 2));
            Quaternion targetRot;
            if (i == exception - 1)
            {
                targetPos[i] = Vector3.Lerp(Left, Right, interval[i]);
                targetPos[i].y = -3f;
                targetPos[i].z = -5f;
                targetRot = Quaternion.identity;
                handpos.Add(new Trs(targetPos[i], scale * 1.8f, targetRot));
            }
            else
            {
                targetPos[i].y += curve;
                targetRot = Quaternion.Slerp(Quaternion.Euler(0, 0, 5f), Quaternion.Euler(0, 0, -5f), interval[i]);
                handpos.Add(new Trs(targetPos[i], scale, targetRot));
            }



            LeftL.z--;
            LeftR.z--;
            RightR.z--;
            RightL.z--;
        }
        return handpos;
    }



    CardStructure SelectCard;
    CardObject OnCard;
    //int index;
    public bool isDrag;
    public bool isHand;
    #region CardManu

    public void SetCardBlock(bool check)
    {
        foreach (var card in Hand)
        {
            card.OpInvoke(0f, check);
        }
    }

    public void CardMouseOver(CardStructure Card)
    {
        if (!isDrag)
        {
            OnCard = Card.obj;
            if (Card.IsOperatable(true))
            {
                //SelectCard = Card;
                //Alignment(Hand.IndexOf(Card) + 1);
                ExAlignment(Card);
                //index = Hand.IndexOf(Card) + 1;

                //Card.TooltipOn();
            }
        }

    }
    public void CardMouseExit(CardStructure Card)
    {
        OnCard = null;
        if (!isDrag)
        {
            if (Card.IsOperatable(true))
            {
                //SelectCard = null;
                ExAlignment(null);
            }
        }


    }
    public void CardMouseDown(CardStructure Card)
    {
        if (cardCell.IsPossibleClick(Card))
        {
            if (PlayerManager.Instance.ManaCheck(Card.property.Cost))
            {
                if (!isDrag)
                {
                    if (Card.IsOperatable(true))
                    {
                        SelectCard = Card;
                        isDrag = true;
                        AudioManager.Instance.Play("CardHandle", PlayType.Loop, true);
                        AudioManager.Instance.Play("CardPlaying");


                    }
                }
            }
        }

    }



    public void CardMouseUp(CardStructure Card)
    {
        linedraw.SetActive(false);
        if (SelectCard != null)
        {
            AudioManager.Instance.Stop("CardHandle", true);
            SelectCard.OpInvoke(0f, false);
            if (SelectCard.type == Type.Attack)
            {
                if (isDrag)
                {

                    if (!isHand)
                    {
                        if (target == null)
                        {
                            SelectCard.OpInvoke(0f, true);
                        }
                        else
                        {
                            if (targetCell.IsActive())
                            {
                                if (targetCell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                                {
                                    Structure tempTarget = targetCell.GetStructure();

                                    CardPlay(SelectCard);

                                    if (tempTarget != null)
                                    {
                                        GlobalEventManager.Instance.OnAttack(tempTarget, SelectCard);
                                    }

                                    TutorialManager.Instance.ExecuteFlag("NegoTipOn", target);
                                }
                                else
                                {
                                    target.UIs.StringSpawn(LocalizationManager.GetLocalizedText("TargetingGuide"), Color.yellow);
                                    AudioManager.Instance.Play("TargetBlock");

                                    SelectCard.OpInvoke(0f, true);
                                }
                            }
                            else
                            {
                                SelectCard.OpInvoke(0f, true);
                            }
                        }
                        //Alignment();
                        ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
                    }
                    else
                    {
                        SelectCard.OpInvoke(0f, true);
                    }

                    TargetMouseExit();
                    isDrag = false;
                }

                //TargetMouseExit();
                //SelectCard.RangeCellOut();
                //SelectCard.SpellCellOut();

            }
            else if (SelectCard.type == Type.Spell)
            {
                if (isDrag)
                {
                    isDrag = false;
                    if (!isHand)
                    {
                        cardCell.SpellCellOut(SelectCard);
                        CardPlay(SelectCard);
                        //Alignment();
                        ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
                    }
                    else
                    {
                        SelectCard.OpInvoke(0f, true);
                    }
                    isSpellCard = false;
                }
            }
            else
            {
                if (isDrag)
                {
                    isDrag = false;
                    if (!isHand)
                    {
                        if (targetCell != null)
                        {
                            if (targetCell.IsMovable())
                            {
                                CardPlay(SelectCard);
                            }
                            else
                            {
                                SelectCard.OpInvoke(0f, true);
                            }
                        }
                        else
                        {
                            SelectCard.OpInvoke(0f, true);
                        }

                        //Alignment();
                        ActionQueueManager.Instance.EnqueueVoidAction(() => Alignment());
                    }
                    else
                    {
                        SelectCard.OpInvoke(0f, true);
                    }


                }
            }

            cardCell.RangeCellOut(SelectCard);

        }



        SelectCard = null;
        Alignment();
    }

    public void CardPlay(CardStructure temp, bool IsAuto = false)
    {
        GoToUsePos(temp, 0.3f);
        //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => GoToUsePos(temp), 0.3f);
        ActionQueueManager.Instance.EnqueueEmpty(0.35f);
        play.Play(this, temp, PlayerManager.Instance, IsAuto);

        TutorialManager.Instance.ExecuteFlag("TurnEndTip");
    }
    public void CardDrawPlay(CardStructure temp, bool IsAuto = false)
    {
        GoToUsePos(temp, 0.3f);
        //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => GoToUsePos(temp), 0.3f);
        ActionQueueManager.Instance.EnqueueEmpty(0.35f);
        play.Play(this, temp, PlayerManager.Instance, IsAuto);

        TutorialManager.Instance.ExecuteFlag("TurnEndTip");
    }

    #endregion

    void Drag()
    {
        Vector3 mousePos = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, SelectCard.obj.originTrs.pos.z);
        if (SelectCard.type == Type.Attack)
        {
            Vector3 pos = SelectCard.obj.originTrs.pos;
            pos.y = -3.5f;
            //Trs attackPos = new Trs(pos, new Vector3(1f, 1f, 1f) * 1.3f, Quaternion.identity);
            ExAlignment(SelectCard);

            SelectCard.obj.move.BasicMove(attackCardPos, 0.15f);
            if (!isHand)
            {
                linedraw.SetActive(true);
                linedraw.DrawCurve(SelectCard.gameObject.transform.position, mousePos);
                if (target != null && targetCell.IsActive())
                {
                    if (targetCell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                    {
                        linedraw.SetColor(true);
                    }
                    else
                    {
                        linedraw.SetColor(false);
                    }
                }
                else
                {
                    linedraw.SetColor(false);
                }
            }
            else
            {
                linedraw.SetActive(false);
                SelectCard.obj.move.BasicMove(new Trs(mousePos, origin.scl, Quaternion.identity), 0.1f);
            }
        }
        else if (SelectCard.type == Type.Spell)
        {
            ExAlignment(SelectCard);
            SelectCard.obj.move.MoveImmediate(new Trs(mousePos, origin.scl, Quaternion.identity), 0.1f);

            isSpellCard = true;
            if (!isHand)
            {
                //SelectCard.SpellCellChoice();
                cardCell.SpellCellChoice(SelectCard);
            }
            else
            {
                cardCell.SpellCellOut(SelectCard);
            }

        }
        else
        {
            Vector3 pos = SelectCard.obj.originTrs.pos;
            pos.y = -3.5f;
            //Trs attackPos = new Trs(pos, new Vector3(1f, 1f, 1f) * 1.3f, Quaternion.identity);
            ExAlignment(SelectCard);

            SelectCard.obj.move.BasicMove(attackCardPos, 0.15f);
            if (!isHand)
            {



                linedraw.SetActive(true);
                //linedraw.DrawCurve(SelectCard.obj.originTrs.pos, mousePos);
                linedraw.DrawCurve(SelectCard.gameObject.transform.position, mousePos);

                if (targetCell != null)
                {
                    linedraw.SetColor(true);
                }
                else
                {
                    linedraw.SetColor(false);
                }
            }
            else
            {
                linedraw.SetActive(false);
                SelectCard.obj.move.BasicMove(new Trs(mousePos, origin.scl, Quaternion.identity), 0.1f);
            }
        }

        if (!isHand)
        {

            cardCell.RangeCellChoice(SelectCard);
        }
        else
        {
            cardCell.RangeCellOut(SelectCard);

        }

    }



    public bool isSpellCard;

    void DetectCardArea()
    {
        if (handArea.bounds.Contains(Camera.main.ScreenToWorldPoint(Input.mousePosition)))
        {
            isHand = true;
        }
        else
        {
            isHand = false;
        }
    }



    public Structure target;

    public LineCell targetCell;

    public LineCell OnCell;

    public void TargetMouseEnter(LineCell cell)
    {
        OnCell = cell;
        if (!isSpellCard)
        {

            if (SelectCard != null)
            {
                if (cardCell.IsPossible(SelectCard))
                {
                    switch (SelectCard.ctarget)
                    {
                        case CardTarget.All:
                            //targetCell = cell;
                            if (isDrag)
                            {
                                targetCell = cell;

                                if (cell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                                {
                                    //SelectCard.SetTarget(target);
                                    cardCell.CellChoice(SelectCard, targetCell);
                                }

                                target = cell.GetStructure();
                            }
                            break;
                        case CardTarget.Enemy:
                            if (cell.row != PlayerManager.Instance.row)
                            {
                                //targetCell = cell;
                                if (isDrag)
                                {
                                    targetCell = cell;

                                    if (cell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                                    {
                                        //SelectCard.SetTarget(target);
                                        cardCell.CellChoice(SelectCard, targetCell);
                                    }

                                    target = cell.GetStructure();
                                }
                            }
                            break;
                        case CardTarget.Allies:
                            if (cell.row == PlayerManager.Instance.row)
                            {
                                //targetCell = cell;
                                if (isDrag)
                                {
                                    targetCell = cell;

                                    if (cell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                                    {
                                        //SelectCard.SetTarget(target);
                                        cardCell.CellChoice(SelectCard, targetCell);
                                    }

                                    target = cell.GetStructure();
                                }
                            }
                            break;
                    }
                }

            }



        }

    }


    public void TargetMouseExit()
    {
        OnCell = null;
        if (!isSpellCard)
        {
            if (isDrag)
            {
                cardCell.CellOff(SelectCard, targetCell);
            }
            target = null;
            targetCell = null;
            if (isDrag)
            {
                //SelectCard.SetTarget(target);
            }
        }

    }



}
