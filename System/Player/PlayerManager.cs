using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using System.Linq;

public class PlayerManager : StructureManager
{
    public static PlayerManager Instance;

    //public PlayerStructure pStructure = new PlayerStructure();
    public PlayerStructure pStructure; // 플레이어 기물

    public List<Structure> FriendlyStructures; // 필드 위의 플레이어 포함 아군 기물 전체
    public List<FriendlyStructure> AlliesStructure; // 필드 위의 플레이어 제외 아군 기물

    [SerializeField] GameObject PlayerObject;
    [SerializeField] GameObject alliesObject;


    public List<FriendlyStructure> fStructures = new List<FriendlyStructure>(); // 아군 기물 전체
    public Stack<FriendlyStructure> EmptyStructures = new Stack<FriendlyStructure>(); // 빈 아군 기물

    public PlayerInfo playerInfo;

    public PlayerNums currentPlayer;

    public event Action Die;

    [SerializeField] TextMeshProUGUI manaText;

    public RectTransform iconRect;

    public void SetManaText(int input)
    {
        manaText.text = input.ToString();
        if (input == 0)
        {
            manaEffect.SetActive(false);
            manaText.color = new Color(0.25f, 0.5f, 0.5f);
        }
        else
        {
            manaEffect.SetActive(true);
            manaText.color = new Color(0.6f, 1f, 1f);
        }
    }
    public GameObject manaEffect;

    int merNum;
    int maxMerNum = 8;
    public int maxFieldNumber = 6;
    public bool IsEnoughField()
    {
        if (AlliesStructure.Count < maxFieldNumber)
        {
            return true;
        }

        return false;
    }

    public HeroSkill heroSkill;

    public int MerNum
    {
        get
        {
            return merNum;
        }
        set
        {
            merNum = value;
            merText.text = merNum.ToString();
        }
    }
    public int MaxMerNum
    {
        get
        {
            return maxMerNum;
        }
        set
        {
            maxMerNum = value;
        }
    }
    public TextMeshProUGUI merText;
    public TextMeshProUGUI merMaxText;


    //public int numOfMerc = 0;

    public NumberAnimation Hp;
    public NumberAnimation MaxHp;

    public UIToolTipHandle hpTooltip;

    public void HpUISet(int hp, int max)
    {
        TooltipContent tempContent = new TooltipContent();
        tempContent.header = LocalizationManager.GetLocalizedText("PlayerHp-Header");

        string hpStatusTemplate = LocalizationManager.GetLocalizedText("PlayerHp-Description");
        tempContent.content = string.Format(hpStatusTemplate,
                                          TextParsing.Coloring(hp.ToString(), Color.red),
                                          TextParsing.Coloring(max.ToString(), Color.red));

        hpTooltip.SetAddTooltip(tempContent);
    }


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

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
#if UNITY_EDITOR
            Debug.Log("k");
            pStructure.ManaSet(5);
            CardManager.Instance.DrawCards(1);
#endif
        }
    }

    public int playerIndex;

    public void PMStart(int index) // 3번 셋업
    {
        alliesPanel.Setup();

        Create();
        SetUp(index);
        heroSkill.Setup(playerInfo.playerNums[index].skillIndex);
        playerIndex = index;
    }

    public void HpSet(int input, int maxInput)
    {
        pStructure.MaxHp = maxInput;
        pStructure.Hp = input;
    }

    public void Create()
    {
        GameObject player = Instantiate(PlayerObject);
        pStructure = player.GetComponent<PlayerStructure>();
        pStructure.awakeSet();
        for (int i = 0; i < 9; i++)
        {
            GameObject f = Instantiate(alliesObject);
            var st = f.GetComponent<FriendlyStructure>();
            st.awakeSet();
            EmptyStructures.Push(st);
        }
    }

    public List<EnemyProperty> AlliesProperty()
    {
        List<EnemyProperty> temp = new List<EnemyProperty>();

        foreach (var f in fStructures)
        {
            if (f.property.isCatchable)
            {
                temp.Add(f.property);
            }
        }
        return temp;
    }

    public bool IsPlayerIn()
    {
        foreach (var structure in FriendlyStructures)
        {
            if (structure == pStructure)
            {
                return true;
            }
        }
        return false;
    }

    public AlliesPanel alliesPanel;

    public bool IsEmptySpace()
    {
        if (MerNum < MaxMerNum)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public FriendlyStructure AlliesIn(EnemyProperty property)
    {

        FriendlyStructure fs = EmptyStructures.Pop();
        fStructures.Add(fs);
        fs.SetUp(property);
        Debug.Log("NegoAfter : " + fs.property.IsElite);
        MerNum++;

        alliesPanel.Get(fs);

        return fs;
    }

    public FriendlyStructure AlliesIn(EnemyProperty property, Pair<int, int> coordinate)
    {
        FriendlyStructure fs = EmptyStructures.Pop();
        fStructures.Add(fs);
        fs.SetUp(property);
        MerNum++;

        alliesPanel.Get(fs);

        // 좌표 기반 배치 시도는 여기서 BatchManager 메서드 호출
        BatchManager.Instance.PlaceLoadedStructure(fs, coordinate);

        return fs;
    }


    public void AlliesOut(FriendlyStructure structure)
    {
        alliesPanel.Lose(structure);

        fStructures.Remove(structure);
        EmptyStructures.Push(structure);
        FriendlyStructures.Remove(structure);
        AlliesStructure.Remove(structure);
        BatchManager.Instance.EraseFromBB(structure);
        if (structure.cell != null)
        {
            structure.cell.DeActiveStructure(structure);
        }

        MerNum--;

        GlobalEventManager.Instance.OnAnyoneDie(structure);
    }

    public void AbandonAllies()
    {
        FriendlyStructure structure = fStructures[Utils.GetRandomIndex(0, fStructures.Count)];

        alliesPanel.Lose(structure);

        fStructures.Remove(structure);
        EmptyStructures.Push(structure);
        FriendlyStructures.Remove(structure);
        AlliesStructure.Remove(structure);
        BatchManager.Instance.EraseFromBB(structure);
        if (structure.cell != null)
        {
            structure.cell.DeActiveStructure(structure);
        }
        MerNum--;

        ActionQueueManager.Instance.EnqueueVoidAction(() => UIEffectManager.Instance.VFXPull("RelicExplosion", iconRect.position, 5f));
    }

    public EnemyStructure GetRandomAllies()
    {
        if (fStructures.Count == 0)
        {
            return null;
        }

        FriendlyStructure structure = fStructures[Utils.GetRandomIndex(0, fStructures.Count)];

        return structure;
    }

    public EnemyStructure GetStructure(EnemyProperty property)
    {
        return fStructures.FirstOrDefault(x => x.property == property);
    }

    public void AbandonAll()
    {
        while (fStructures.Count > 0)
        {
            AbandonAllies();
        }
    }

    public void AbandonAllies(EnemyProperty property)
    {
        FriendlyStructure ally = null;

        foreach (var fs in fStructures)
        {
            if (fs.property == property)
            {
                ally = fs;
                break;
            }
        }


        if (ally != null)
        {
            alliesPanel.Lose(ally);

            fStructures.Remove(ally);
            EmptyStructures.Push(ally);
            FriendlyStructures.Remove(ally);
            AlliesStructure.Remove(ally);
            BatchManager.Instance.EraseFromBB(ally);
            if (ally.cell != null)
            {
                ally.cell.DeActiveStructure(ally);
            }

            MerNum--;
            ActionQueueManager.Instance.EnqueueVoidAction(() => UIEffectManager.Instance.VFXPull("RelicExplosion", iconRect.position, 5f));
        }
    }

    public void FieldOut(Structure structure)
    {
        FriendlyStructures.Remove(structure);
        if (structure is FriendlyStructure fStructure)
        {
            AlliesStructure.Remove(fStructure);
        }
        structure.FieldOut();
        structure.gameObject.SetActive(false);

        
    }


    public void GiveUp()
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.BgmPause());
        ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.SceneBackground("DefeatTheme"));
        ActionQueueManager.Instance.EnqueueVoidAction(() => LoadOutManager.Instance.enterM.DefeatPanelOn());
        ActionQueueManager.Instance.EnqueueVoidAction(() => ActionQueueManager.Instance.Queueing(false));
    }


    public void BattleReady()
    {
        //FrontS.Clear();
        //BackS.Clear();
        row.ResetStructure();
        FriendlyStructures.Clear();
        AlliesStructure.Clear();

        BatchManager.Instance.BattleReady(fStructures);
        
        

    }




    public void BattleEnd()
    {
        foreach (var friend in FriendlyStructures)
        {
            friend.FieldOut();
            friend.gameObject.SetActive(false);
        }
        //pStructure.BattleEndStructure();
        ClearLine();
        row.ResetStructure();
        FriendlyStructures.Clear();
        AlliesStructure.Clear();
        //FriendlyStructures.Clear();
        //AlliesStructure.Clear();
    }


    public void SetUp(int index)
    {
        currentPlayer = playerInfo.playerNums[index];
        pStructure.SetUp(currentPlayer);
        Die += PlayerDie;


        GlobalEventManager.Instance.BattleEnd += PayUpKeep;
        pStructure.gameObject.SetActive(false);

        MiddleStructure = new GameObject();
        middle = MiddleStructure.AddComponent<Structure>();
        MiddleStructure.transform.position = new Vector3(-4.5f, 0f, 0f);
    }

    public void SetField(Structure structure)
    {
        FriendlyStructures.Add(structure);
        if (structure is PlayerStructure player)
        {
            TurnManager.Instance.isReady = true;
            structure.FieldIn();
        }
        if (structure is FriendlyStructure friendlyStructure)
        {
            TutorialManager.Instance.ExecuteFlag("StartButtonLock", false);
            TutorialManager.Instance.ExecuteFlag("AlliesTip", false);


            AlliesStructure.Add(friendlyStructure);
            friendlyStructure.FieldIn();
        }
        structure.gameObject.SetActive(true);
    }



    public void PlayerBTS()
    {
        pStructure.BeforeTurnStart();
    }

    public void AlliesBTS()
    {
        foreach (var structure in AlliesStructure)
        {
            structure.BeforeTurnStart();
            structure.commandIcon.Emphasize();
        }
    }



    public void PlayerHpManu(int input)
    {
        pStructure.HpManu(input);
    }
    public void PlayerMpManu(int input)
    {
        pStructure.ManaSet(input);
    }

    
    public bool ManaCheck(int num)
    {
        if (pStructure.Mana >= num)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void PlayerDie()
    {
        pStructure.gameObject.SetActive(false);
    }

    public void PTurnEndBuff()
    {
        pStructure.BuffMinus();
    }

    public void ATurnEndBuff()
    {
        for (int i = AlliesStructure.Count - 1; i >= 0; i--)
        {
            AlliesStructure[i].BuffMinus();
        }
    }
    


    public void SetIcon()
    {
        foreach (var friend in AlliesStructure)
        {
            if (friend.BuffManager.BuffNumber(Buff.Sleep) == 0)
            {
                friend.Behavior.SettingState();
            }
            friend.Behavior.WhoTarget();
            //friend.Behavior.SetIcon();
        }
    }

    public bool IsAlliesExist()
    {
        if (AlliesStructure.Count == 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }


    public void AlliesBehavior()
    {
        foreach (var structure in AlliesStructure)
        {
            structure.InstructTooltip();
        }

        StartCo();
    }

    public void SetNextBehavior()
    {
        foreach (var friend in AlliesStructure)
        {
            friend.Behavior.SetState();
            friend.Behavior.WhoTarget();
        }
    }

    IEnumerator CoWait;
    void StartCo()
    {
        CoWait = Waitt();
        
        
        StartCoroutine(CoWait);
    }

    public void SetAlliesInstructed()
    {
        foreach (var structure in AlliesStructure)
        {
            structure.SetInstruct(false);
        }
    }


    void StopCo()
    {
        StopCoroutine(CoWait);
        CoWait = null;
    }

    IEnumerator Waitt()
    {
        ActionQueueManager.Instance.EnqueueVoidAction(DoNoting, 0.7f);

        List<FriendlyStructure> eStructures = new List<FriendlyStructure>();
        //eStructures.Reverse();
        foreach (var cell in row.AllCells)
        {
            if (cell.IsActive())
            {
                if (cell.GetStructure() is FriendlyStructure)
                {
                    FriendlyStructure eStructure = cell.GetStructure() as FriendlyStructure;
                    eStructures.Add(eStructure);
                }
            }
        }
        eStructures.Reverse();
        foreach (var eStructure in eStructures)
        {
            eStructure.StructureOutLine(true);

            if (eStructure.state == State.Live)
            {
                if (eStructure.BuffManager.BuffNumber(Buff.Sleep) == 0)
                {
                    eStructure.PlaySound();
                    ActionQueueManager.Instance.EnqueueVoidAction(DoNoting, 0.2f);
                    eStructure.Behavior.Behavior();
                    if (eStructure.state == State.Live)
                    {
                        ActionQueueManager.Instance.EnqueueVoidAction(() => eStructure.Behavior.IsAfterBehavior = false);
                        ActionQueueManager.Instance.EnqueueVoidAction(() => eStructure.cell.LookReset());
                    }
                }
                else
                {
                    ActionQueueManager.Instance.EnqueueVoidAction(DoNoting, 0.2f);
                    ActionQueueManager.Instance.EnqueueVoidAction(() => eStructure.Behavior.IsAfterBehavior = false);
                    ActionQueueManager.Instance.EnqueueVoidAction(() => eStructure.cell.LookReset());
                }
            }


            eStructure.StructureOutLine(false);
            EnemyManager.Instance.IfBattleEnd();
            if (TurnManager.Instance.turn == ETurn.ReadyTurn)
            {
                break;
            }
        }

        if (TurnManager.Instance.turn == ETurn.AlliesTurn)
        {
            ActionQueueManager.Instance.EnqueueVoidAction(TurnManager.Instance.AlliesTurnEnd);
        }


        yield return null;
    }

    public void SetNext()
    {
        List<FriendlyStructure> eStructures = new List<FriendlyStructure>();
        //eStructures.Reverse();
        foreach (var cell in row.AllCells)
        {
            if (cell.IsActive())
            {
                if (cell.GetStructure() is FriendlyStructure)
                {
                    FriendlyStructure eStructure = cell.GetStructure() as FriendlyStructure;
                    eStructures.Add(eStructure);
                }
            }
        }
        eStructures.Reverse();



        foreach (var eStructure in eStructures)
        {
            if (eStructure.state == State.Live)
            {
                ActionQueueManager.Instance.EnqueueVoidAction(() =>
                {
                    if (eStructure.state == State.Live)
                    {
                        if (eStructure.Behavior != null)
                        {
                            eStructure.Behavior.PredictBack();

                        }
                    }
                });
            }
        }


        //ActionQueueManager.Instance.EnqueueVoidAction(SetNextBehavior);
        SetNextBehavior();

        foreach (var eStructure in eStructures)
        {
            if (eStructure.state == State.Live)
            {
                var local = eStructure;
                ActionQueueManager.Instance.EnqueueVoidAction(() =>
                {
                    if (local.state == State.Live && local.Behavior != null)
                    {
                        local.Behavior.IsAfterBehavior = true;
                    }
                });
            }

            if (eStructure.state == State.Live)
            {
                var local = eStructure;
                ActionQueueManager.Instance.EnqueueVoidAction(() =>
                {
                    if (local.state == State.Live && local.cell != null)
                    {
                        local.cell.LookReset();
                    }
                });
            }
        }
    }


    void DoNoting()
    {

    }


    public void PayUpKeep()
    {
        for (int i = fStructures.Count - 1; i >= 0; i--)
        {
            if (!StageManager.Instance.Moneys.MoneySet(-fStructures[i].upkeep))
            {
                //AlliesOut(fStructures[i]);
            }
        }

    }

}
