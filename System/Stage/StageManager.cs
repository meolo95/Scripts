using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UI;
using static Cinemachine.DocumentationSortingAttribute;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance;

    List<Property> OriginalDeck = new List<Property>();

    public void OriginRemove(Property property)
    {
        OriginalDeck.Remove(property);
    }

    public List<Property> OriginBase()
    {
        return OriginalDeck;

    }
    

    public List<Property> OriginPackBase()
    {
        List<Property> temp = new List<Property>();
        foreach (Property prop in OriginalDeck)
        {
            if (prop.isPackable)
            {
                temp.Add(prop);
            }
        }
        return temp;
    }

    public List<Property> OriginEnforceBase()
    {
        List<Property> temp = new List<Property>();
        foreach (Property prop in OriginalDeck)
        {
            if (prop.enforce != prop.maxEnforce)
            {
                temp.Add(prop);
            }
        }
        return temp;
    }

    [SerializeField] GameObject camobj;
    [SerializeField] Camera cam;
    [SerializeField] Transform map;
    //[SerializeField] UIBasic MapC;
    //[SerializeField] UIBasic Back;

    public MoneyManu Moneys;
    public Merchant selector;
    public EventSelector eventor;
    public ItemSelector itemSelector;
    public EnemySelector enemySelector;
    
    public ActiveInformation activeInformation = new ActiveInformation();

    //private int unlockLevel = 0;




    public MapMaker Maker;

    public MapMaker CurrentMap()
    {
        return Maker;
    }

    public void NodeSet(Node node)
    {
        Maker.CurrentNode = node;
        Maker.pathCache.Rebuild(node);
    }

    public MapMaker[] maps;
    public MapMaker[] tutorialMaps;
    public BoardLightManager lighter;

    public int floorType = -1;
    public void MapChange(int stageLevel, int stageType = -1)
    {
        foreach (var map in maps)
        {
            map.SetOnMap(false);
        }
        foreach (var map in tutorialMaps)
        {
            map.SetOnMap(false);
        }

        if (IsTutorial())
        {
            Maker = tutorialMaps[stageLevel];
        }
        else
        {
            if (stageLevel == 0)
            {
                Maker = maps[0];
            }

            if (stageLevel == 1)
            {
                if (stageType != -1)
                {
                    Maker = maps[1 + stageType];
                }
            }
            


            if (stageLevel == 2)
            {
                Maker = maps[3];
            }
        }

        foreach (var map in maps)
        {
            map.BoardSet(false);
        }
        lighter = Maker.BoardSet(true);
    }

    public TaxSystem taxSystem;
    public PlutoSystem plutoSystem;
    public FloorSystem floorSystem;

    public SelectedCard sCard;

    public List<Node> Beforenodes = new List<Node>();
    public List<Node> Clearnodes = new List<Node>();

    //public Vector3 currentPos;


    public bool isOnEvent;

    public Recorder recorder;

    int difficulty;
    
    public int Difficulty
    {
        get { return difficulty; }

        set { difficulty = value; }
    }


    public void AddOrigin(Property property)
    {
        recorder.collectedCards++;
        Property clone = Instantiate(property);

        clone.SetReinforce(property.enforce);
        
        OriginalDeck.Add(clone);
    }
    
    public void AddOrigin(Relics relic)
    {
        Relics clone = Instantiate(relic);
        RelicsManager.Instance.Get(clone);
    }
    
    public void AddOrigin(EnemyProperty property)
    {

        EnemyProperty clone = property.GetEnemy();
        PlayerManager.Instance.AlliesIn(clone);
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
        recorder.playTime += Time.deltaTime;

#if UNITY_EDITOR

        if (Input.GetKeyDown(KeyCode.V))
        {
            EventManager.Instance.specific.OpenPanel();
            EventManager.Instance.specific.SetUp(eventor.Save, 2f);

            NodeSetClick(false);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            EventManager.Instance.specific.OpenPanel();
            EventManager.Instance.specific.SetUp(eventor.Stair, 2f);

            NodeSetClick(false);
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            EventManager.Instance.specific.OpenPanel();
            EventManager.Instance.specific.SetUp(eventor.Engraving, 2f);

            NodeSetClick(false);
        }


#endif
    }

    public bool IsTutorial() => LoadOutManager.Instance.progresser.GetTutorialFloor() < tutorialMaps.Length;

    private void Start()
    {
        FirstSet();
    }

    StartInfo startInfo;

    public void FirstSet()
    {
        //AwakeStart();
        //return;

        startInfo = LoadOutManager.Instance.enterM.startInfo;

        if (startInfo.isSaved)
        {
            SaveStart(SaveSystem.Instance.SavedData());
        }
        else
        {
            AwakeStart();
        }

    }

    public int playerIndex;
    public void SaveStart(RunData save)
    {

        LoadOutManager.Instance.enterM.recorder.SetRecord(save.runRecorder);
        recorder = LoadOutManager.Instance.enterM.recorder;

        playerIndex = save.stageSaveData.playerIndex;

        foreach (var map in maps)
        {
            map.SetUp();
        }

        Difficulty = save.stageSaveData.difficulty;

        floorType = save.stageSaveData.floorType;
        MapChange(save.stageSaveData.floor, floorType);
        //Maker.MapActive(save.stageSaveData.floor);
        Maker.LoadMapFromSave(save.mapNodes, save.stageSaveData.currentNodeID);

        if (save.stageSaveData.bank > 0)
        {
            save.stageSaveData.gold += save.stageSaveData.bank;
            save.stageSaveData.maxInterest = 10;
            Debug.Log($"[세이브 호환] bank {save.stageSaveData.bank}G 를 gold에 추가함");
        }

        Moneys.SetUp
            (save.stageSaveData.gold, save.stageSaveData.basicIncome, save.stageSaveData.moneyRate, save.stageSaveData.maxInterest, save.stageSaveData.rerollLimit, save.stageSaveData.rerollMoney, save.stageSaveData.deletePrice, save.stageSaveData.basicLevelMoney, save.stageSaveData.difficulty);

        RelicsManager.Instance.Set();

        selector.SaveSetUp(Moneys, save.stageSaveData);
        eventor.EventSetup(save.encounteredEvents);

        floorSystem.SetUp(save.stageSaveData.floor);
        plutoSystem.SetUp(floorSystem);

        List<Property> tempCards = new List<Property>();
        foreach (var card in save.cards)
        {
            tempCards.Add(LoadOutManager.Instance.propertySO.GetPropertyByCardNumber(card.id, card.enforce));

        }
        OriginAdd(tempCards);


        PlayerManager.Instance.PMStart(save.stageSaveData.playerIndex);

        PlayerManager.Instance.HpSet(save.playerData.hp, save.playerData.maxHp);

        BatchManager.Instance.PlaceLoadedStructure(PlayerManager.Instance.pStructure, save.playerData.coordinate);


        foreach (var enemyCode in save.mercenaries)
        {
            EnemyProperty temp = LoadOutManager.Instance.enemyProperties.GetEnemyByNumber(enemyCode.id, enemyCode.isElite);
            
            EnemyProperty newTemp = temp.GetEnemy();
            

            FriendlyStructure fStructure = PlayerManager.Instance.AlliesIn(newTemp, enemyCode.coordinate);
            fStructure.MaxHp = enemyCode.maxHP;
            fStructure.Hp = enemyCode.currentHP;

            if (enemyCode.isEquipped)
            {
                RelicsManager.Instance.PieceEquip(enemyCode.equippedRelicNumber, fStructure);
            }
        }

        EnemyManager.Instance.SetUp();



        //RelicsManager.Instance.Set();
        RelicsManager.Instance.DuplicationActiveKeys = save.stageSaveData.DuplicatedRelicKeys;
        RelicsManager.Instance.SetMaxRelicCount(save.stageSaveData.addRelicMax);

        foreach (var relic in save.relics)
        {
            Relics temp = LoadOutManager.Instance.relicsList.GetRelicById(relic.id);
            //temp.stack = relic.stack;

            RelicsManager.Instance.Get(temp, false, relic.equipped, relic.stack);
        }


        BehaviorCommand.Instance.Setup();
        enemySelector.Setup(Difficulty);
        enemySelector.RemoveGroup(save.usedEnemyGroups);

        plutoSystem.PlutoCount = save.stageSaveData.plutoCount;

        selector.Level = save.stageSaveData.level;

        activeInformation.heroSkillKillCount = save.activeInfoData.heroSkillKillCount;
        activeInformation.activeStack = save.activeInfoData.activeKillCount0;
        activeInformation.activeShieldStack = save.activeInfoData.activeStack1;
        activeInformation.activeKillStack = save.activeInfoData.activeStack2;


        //AudioManager.Instance.SceneBackground("MapTheme");
        AudioManager.Instance.PlayMap(floorSystem.FloorNumber, floorType);


        ActionQueueManager.Instance.Queueing(true);

        LoadOutManager.Instance.enterM.CloserUpDown(false);
        StartAgainEvent();


    }

    public void AwakeStart()
    {
        //GlobalEventManager.Instance.BattleEnd += GoToMap;
        //Maker.SetUp();

        recorder = LoadOutManager.Instance.enterM.recorder;
        recorder.Reset();

        if (Utils.Random(0.5f))
        {
            floorType = 0;
        }
        else
        {
            floorType = 1;
        }

        playerIndex = LoadOutManager.Instance.enterM.currentPlayerIndex;

        foreach (var map in maps)
        {
            map.SetUp();
        }
        foreach (var map in tutorialMaps)
        {
            map.SetUp();
        }


        if (IsTutorial())
        {
            LoadOutManager.Instance.progresser.SetTutorialFloor(0);

            MapChange(0);
            Maker.CreatePresetMap();

            selector.levelLock.SetLock(true);
            selector.rerollLock.SetLock(true);
            selector.deleteLock.SetLock(true);

            Difficulty = 1;
        }
        else
        {
            MapChange(0);
            Maker.MapActive(0);

            Difficulty = startInfo.difficulty;
        }

        RelicsManager.Instance.Set();
        SetUp();
        if (IsTutorial())
        {
            //OriginAdd(selector.TutorialStart());
        }
        else
        {
            OriginAdd(selector.BasicStart(playerIndex));
        }    

        PlayerManager.Instance.PMStart(LoadOutManager.Instance.enterM.currentPlayerIndex);
        //InventoryManager.Instance.SetUp();
        EnemyManager.Instance.SetUp();

        LoadOutManager.Instance.enterM.EnterTheTarkov();

        BehaviorCommand.Instance.Setup();
        enemySelector.Setup(Difficulty);

        AudioManager.Instance.PlayMap(floorSystem.FloorNumber, floorType);

        //TutorialManager.Instance.AdditionalPanelOpen(true);


        ActionQueueManager.Instance.Queueing(true);



        //FirstMap();
        if (IsTutorial() )
        {
            TutorialEvent();
        }
        else
        {
            EntranceEvent();
        }
    }

    public void EntranceEvent()
    {
        EventManager.Instance.specific.OpenPanel();
        EventManager.Instance.specific.SetUp(eventor.Entrance, 2f);

        NodeSetClick(false);
    }
    public void TutorialEvent()
    {
        EventManager.Instance.specific.OpenPanel();
        EventManager.Instance.specific.SetUp(eventor.Tutorial, 2f);

        NodeSetClick(false);
    }
    public void StartAgainEvent()
    {
        EventManager.Instance.specific.OpenPanel();
        EventManager.Instance.specific.SetUp(eventor.StartAgain, 2f);

        NodeSetClick(false);
    }

    void OriginAdd(List<Property> cards)
    {
        foreach (Property prop in cards)
        {
            //OriginalDeck.Add(prop.CloneProperty());
            AddOrigin(prop);
        }
    }


    public void CardReinforce()
    {

    }

    public void SetUp()
    {

        Maker.SetUp();
        Moneys.SetUp(Difficulty);
        selector.SetUp(Moneys);
        eventor.EventSetup();
        //taxSystem.SetUp(floorSystem, Moneys);
        floorSystem.SetUp();
        plutoSystem.SetUp(floorSystem);
        //FirstMap();
    }


    #region Nodes

    public bool isNodeClickable;

    public void NodeSetClick(bool check)
    {
        isNodeClickable = check;
    }
    

    void NodeCheck()
    {
        plutoSystem.CountPlus();
        //Maker.WarningStage(plutoSystem.PlutoCount);
        enemySelector.StageLevel = plutoSystem.SetStageLevel();
    }

    public void MapEyesOpen(int input)
    {
        Maker.WarningStage(input);
    }

    IEnumerator StartMap(float delay = 0f)
    {
        yield return new WaitForSeconds(delay);
        yield return new WaitForSeconds(1f);
        IngameUIManager.Instance.FrontBFade(false, 1.5f);
        yield return new WaitForSeconds(1.5f);
        IngameUIManager.Instance.MapOpen();
        IngameUIManager.Instance.present.SequenceActivate(3f);
    }
    public void GoToMap()
    {

        NodeSetClick(true);
        IngameUIManager.Instance.MapOpen();
    }


    public void BackToBattle()
    {
        recorder.combatCount++;
        IngameUIManager.Instance.EventClose();
        IngameUIManager.Instance.MapClose();
        IngameUIManager.Instance.AllBackOff();

        //AudioManager.Instance.SceneBackground("BattleTheme");
        if (IsTutorial())
        {
            AudioManager.Instance.PlayTheme(0, floorType);
        }
        else
        {
            AudioManager.Instance.PlayTheme(floorSystem.FloorNumber, floorType);
        }



        //Back.FadeOnOff(0f, false, 0.7f);
        //IngameUIManager.Instance.BattleUIs();
    }

    public void NodeOutlineActive(int input)
    {
        Maker.NodeOutlineActive(input);
    }
    public void NodeOutlineHide()
    {
        Maker.NodeHide();
    }

    public void MoveToNode(Node node)
    {
        if (node == null)
        {
            node = Maker.GetRandomNode();
        }
        Maker.CurrentNode.PlayerIn(false);
        Maker.NodeOff();
        NodeSet();
        DeleteEvent(node);
        node.SetPlayer();
    }

    public void MoveToGateWay()
    {
        Node node = Maker.GateWay();

        Maker.CurrentNode.PlayerIn(false);
        Maker.NodeOff();
        NodeSet();
        DeleteEvent(node);
        node.SetPlayer();
    }
    

    public void NodeClick(Node node)
    {
        recorder.movedNodes++;
        Maker.NodeOff();
        isOnEvent = true;
        //currentPos = node.transform.position;
        //Clear();

        if (node is PresetNode presetNode)
        {
            if (presetNode.Ntype != NodeType.Empty)
            {
                presetNode.SetTutorialFlag();
            }

            if (presetNode.Ntype == NodeType.Enemy)
            {
                NodeCheck();
                recorder.visitedEnemies++;
                BattleStage(false, presetNode, presetNode.presetEnemy.enemyGrids);
                //NodeCheck();
                return;
            }
            else if (presetNode.Ntype == NodeType.Elite)
            {
                NodeCheck();
                recorder.visitedElites++;
                BattleStage(true, presetNode, presetNode.presetEnemy.enemyGrids);
                //NodeCheck();
                return;
            }
            
        }

        NodeCheck();
        if (node.Ntype == NodeType.Enemy)
        {
            recorder.visitedEnemies++;
            BattleStage(false, node);
        }
        else if (node.Ntype == NodeType.Elite)
        {
            recorder.visitedElites++;
            BattleStage(true, node);
        }
        else
        {

            EventStart(node, node.Ntype);
            
        }
        
        //NodeCheck();
    }

    public void BattleStage(bool check, Node node)
    {
        EnemyStage(check);
        DeleteEvent(node);

        NodeSetClick(false);
    }

    public void BattleStage(bool check, Node node, EnemyRow[] row)
    {
        EnemyStage(row, check, false);
        DeleteEvent(node);

        NodeSetClick(false);
    }

    #endregion

    #region StageType
    public void NodeSet()
    {
        foreach (Node node in Beforenodes)
        {
            node.isAceptable = false;
        }
        Beforenodes.Clear();
    }
    public void Clear()
    {
        for (int i = 0; i < Clearnodes.Count; i++)
        {
            if (!Clearnodes[i].EnemySpawn())
            {
                Clearnodes.Remove(Clearnodes[i]);
            }
        }
    }

    public void DeleteEvent(Node node)
    {
        Maker.NodeSetUp(node, NodeType.Empty, 4);
    }

    public void EnemyStage(bool IsElite = false)
    {
        ActionQueueManager.Instance.Queueing(true);
        BackToBattle();
        EnemyStageStart(IsElite);

    }

    public void EnemyStage(EnemyRow[] enemy, bool IsElite = false, bool isBoss = false)
    {
        ActionQueueManager.Instance.Queueing(true);
        BackToBattle();
        EnemyStageStart(enemy, IsElite, isBoss);
    }

    public void StairStage()
    {
        recorder.maxReachedFloor++;
        Beforenodes.Clear();
        Clearnodes.Clear();

        var progresser = LoadOutManager.Instance.progresser;

        if (IsTutorial())
        {
            int nextTutorialFloor = progresser.GetTutorialFloor() + 1;
            progresser.SetTutorialFloor(nextTutorialFloor);

            if (IsTutorial()) // 다시 체크
            {
                floorSystem.UpStair();
                MapChange(nextTutorialFloor);
                Maker.CreatePresetMap();
            }
            else
            {
                selector.levelLock.SetLock(false);
                selector.rerollLock.SetLock(false);
                selector.deleteLock.SetLock(false);

                floorSystem.UpStair();
                MapChange(floorSystem.FloorNumber);
                Maker.MapActive(floorSystem.FloorNumber);
            }
        }
        else
        {
            floorSystem.UpStair();
            MapChange(floorSystem.FloorNumber, floorType);
            Maker.MapActive(floorSystem.FloorNumber);
        }

        //taxSystem.SetFloorNumber();
        plutoSystem.NewStair();
        NodeCheck();

        StartCoroutine(StartMap(1f));

        if (IsTutorial())
        {
            AudioManager.Instance.PlayMap(0, floorType);
        }
        else
        {
            AudioManager.Instance.PlayMap(floorSystem.FloorNumber, floorType);
        }
    }

    public void LevelUpStage(Node node)
    {

    }

    bool isElite;
    bool isBoss;

    public void EnemyStageStart(bool IsElite = false)
    {
        isElite = IsElite;
        isBoss = false;
        IngameUIManager.Instance.BattleIn();
        CardManager.Instance.Shuffle(OriginBase());
        EnemyManager.Instance.BattleReady(enemySelector.GetGroup(floorSystem.FloorNumber, plutoSystem.PlutoCount), IsElite);
        if (IsElite)
        {
            selector.RelicReroll();
        }
        TurnManager.Instance.BattleReady();
        PlayerManager.Instance.BattleReady();
        //Camera.main.orthographicSize = 5f;
    }

    public void EnemyStageStart(EnemyRow[] enemy, bool isElite = false, bool isBoss = false)
    {
        this.isElite = isElite;
        this.isBoss = isBoss;
        IngameUIManager.Instance.BattleIn();
        CardManager.Instance.Shuffle(OriginBase());
        EnemyManager.Instance.BattleReady(enemy, isElite);
        if (isElite)
        {
            selector.RelicReroll();
        }
        TurnManager.Instance.BattleReady();
        PlayerManager.Instance.BattleReady();
    }


    public void EnemyStageEnd()
    {
        if (!plutoSystem.Possiblility())
        {
            
            GlobalEventManager.Instance.OnBattleEnd();

            if (isBoss)
            {
                BossClear();
            }
            else
            {
                if (isElite)
                {
                    selector.RelicPanelOn();
                }
                else
                {
                    selector.PanelOn();
                }
            }

            IngameUIManager.Instance.AllBackOn();

            Moneys.Interest();
            Moneys.GetBasicMoney();


            if (IsTutorial())
            {
                AudioManager.Instance.PlayMap(0, floorType);
            }
            else
            {
                AudioManager.Instance.PlayMap(floorSystem.FloorNumber, floorType);
            }

            activeInformation.heroSkillUseCount = 0;
            PlayerManager.Instance.heroSkill.BattleEnd();
        }
    }

    public void BossClear()
    {
        if (floorSystem.FloorNumber == 2)
        {
            Relics relic = RelicsManager.Instance.RelicByNumberFromAll(98);
            Relics relic2 = RelicsManager.Instance.RelicByNumberFromAll(104);
            RelicsManager.Instance.Get(relic2);
            RelicsManager.Instance.Get(relic);
        }



        EventManager.Instance.specific.OpenPanel();

#if DEMO_BUILD
        DeleteEvent(Maker.CurrentNode);
        EventManager.Instance.specific.SetUp(eventor.FirstBossClear, 2f);
#else

        switch (floorSystem.FloorNumber)
        {
            case 0:
                EventManager.Instance.specific.SetUp(eventor.FirstBossClear, 2f);
                break;
            case 1:
                EventManager.Instance.specific.SetUp(eventor.SecondBossClear, 2f);
                break;
            case 2:
                EventManager.Instance.specific.SetUp(eventor.LastBossClear, 2f);
                break;
        }

#endif


        NodeSetClick(false);


        //EscapeTheTarkov();
    }


    public void EventStart(Node node, NodeType nType)
    {
        if (node is PresetNode presetNode)
        {
            switch (nType)
            {
                case NodeType.Random:
                    recorder.visitedNeutralEvents++;
                    EventManager.Instance.specific.OpenPanel();
                    EventManager.Instance.specific.SetUp(presetNode.presetEvent, 2f);

                    DeleteEvent(node);
                    NodeSetClick(false);

                    return;
                case NodeType.Empty:
                    return;
                case NodeType.Start:
                    return;
                case NodeType.Stair:
                    EventManager.Instance.specific.OpenPanel();
                    EventManager.Instance.specific.SetUp(presetNode.presetEvent, 2f);
                    DeleteEvent(node);
                    NodeSetClick(false);
                    return;
                case NodeType.Save:
                    EventManager.Instance.specific.OpenPanel();
                    EventManager.Instance.specific.SetUp(presetNode.presetEvent, 2f);
                    DeleteEvent(node);
                    NodeSetClick(false);
                    return;

            }
        }

        int n = Utils.GetRandomIndex(0, 100);
        switch (nType)
        {
            case NodeType.Stair:
                EventManager.Instance.specific.OpenPanel();
                EventManager.Instance.specific.SetUp(eventor.Stair, 2f);

                NodeSetClick(false);
                break;
            case NodeType.Save:
                EventManager.Instance.specific.OpenPanel();
                EventManager.Instance.specific.SetUp(eventor.Save, 2f);

#if DEMO_BUILD
                //DeleteEvent(node);
#else
                DeleteEvent(node);
#endif

                NodeSetClick(false);
                break;
            case NodeType.Heal:
                EventManager.Instance.specific.OpenPanel();
                EventManager.Instance.specific.SetUp(eventor.Heal, 2f);
                DeleteEvent(node);

                NodeSetClick(false);
                break;
            case NodeType.Bank:
                EventManager.Instance.specific.OpenPanel();
                EventManager.Instance.specific.SetUp(eventor.Bank, 2f);
                DeleteEvent(node);

                NodeSetClick(false);
                break;

            case NodeType.Reinforcement:
                EventManager.Instance.specific.OpenPanel();
                EventManager.Instance.specific.SetUp(eventor.Reinforce, 2f);
                DeleteEvent(node);

                NodeSetClick(false);
                break;

            case NodeType.Random:

                recorder.visitedNeutralEvents++;
                if (n <= 4)
                {
                    //BattleStage(false, node);

                    EventManager.Instance.specific.OpenPanel();
                    EventManager.Instance.specific.SetUp(eventor.Ambush, 2f);
                    DeleteEvent(node);

                    NodeSetClick(false);

                    break;
                }

                EventManager.Instance.specific.OpenPanel();
                EventManager.Instance.specific.SetUp(eventor.RandomEvent(), 2f);
                DeleteEvent(node);

                NodeSetClick(false);
                break;
            case NodeType.Empty:
                if (n <= 2)
                {
                    //BattleStage(false, node);

                    EventManager.Instance.specific.OpenPanel();
                    EventManager.Instance.specific.SetUp(eventor.Ambush, 2f);
                    //DeleteEvent(node);

                    NodeSetClick(false);

                    break;
                }
                else
                {
                    SaveSystem.Instance.SaveGame();
                }

                    break;
            case NodeType.Start:
                SaveSystem.Instance.SaveGame();
                break;
            case NodeType.Boss:

                EventManager.Instance.specific.OpenPanel();

                switch(floorSystem.FloorNumber)
                {
                    case 0:
                        EventManager.Instance.specific.SetUp(eventor.FirstBoss, 2f);
                        break;
                    case 1:
                        if (floorType == 0)
                        {
                            EventManager.Instance.specific.SetUp(eventor.SecondBoss, 2f);
                        }
                        else
                        {
                            EventManager.Instance.specific.SetUp(eventor.SecondBoss2, 2f);
                        }
                        break;
                    case 2:
                        EventManager.Instance.specific.SetUp(eventor.LastBoss, 2f);
                        break;
                }

                //DeleteEvent(node);
                NodeSetClick(false);

                break;

            case NodeType.Stash:

                EventManager.Instance.specific.OpenPanel();
                EventManager.Instance.specific.SetUp(eventor.Stash, 2f);
                DeleteEvent(node);

                NodeSetClick(false);

                break;

            case NodeType.Engraving:

                EventManager.Instance.specific.OpenPanel();
                EventManager.Instance.specific.SetUp(eventor.Engraving, 2f);
                DeleteEvent(node);

                NodeSetClick(false);

                break;
        }
    }

#endregion

    #region Reward
    public void ReRoll()
    {
        selector.ReRollCard();
    }

    public void Lock()
    {
        selector.Lock();
    }
    public void LevelUp()
    {
        selector.LevelUp();
    }
    public void RemoveDeck()
    {
        selector.DeletePanel();
    }
    public void MerchantPanelOff()
    {
        if (IsTutorial())
        {
            if (selector.isCardChoosen)
            {
                selector.RewardDeActive();
                GoToMap();
                SaveSystem.Instance.SaveGame();
                enemySelector.RemoveGroup();
            }
            else
            {
                selector.selectWarning.OpenThenClose(0f, 0f, 0.5f, 2f);
            }
        }
        else
        {
            selector.RewardDeActive();
            GoToMap();
            SaveSystem.Instance.SaveGame();
            enemySelector.RemoveGroup();
        }


    }
    #endregion




    public void EscapeTheTarkov()
    {
        recorder.finalGold = Moneys.Money;
        IngameUIManager.Instance.Block(true);
        AudioManager.Instance.SceneBackground("EscapeTheme");
        LoadOutManager.Instance.enterM.SetGameEnd(true);
        LoadOutManager.Instance.enterM.inventory.Setup();
        isOnEvent = true;
    }

    public void StashOpen()
    {
        IngameUIManager.Instance.Block(true);
        LoadOutManager.Instance.enterM.SetGameEnd(true);
        LoadOutManager.Instance.enterM.inventory.Setup(true);
    }

    public void StashLose(List<Property> cards, List<Relics> relics, List<EnemyProperty> allies)
    {
        //RelicsManager.Instance.Lose(relic);

        foreach (var card in cards)
        {
            ReinforceManager.Instance.CardRemove(card);
        }
        foreach (var relic in relics)
        {
            RelicsManager.Instance.Lose(relic);
        }
        foreach (var ally in allies)
        {
            PlayerManager.Instance.AbandonAllies(ally);
        }
    }


    public void GetResultPanel()
    {

    }

    

    public int IsAlliesSleep(int input)
    {
        int sleepStack = 0;
        switch (floorSystem.FloorNumber)
        {
            case 0:
                sleepStack = input - 4;
                break;

            case 1:
                sleepStack = input - 7;
                break;
        }

        sleepStack = Mathf.Max(0, sleepStack);
        if (sleepStack > 0)
        {
            sleepStack++;
        }
        return sleepStack;

    }



}




[System.Serializable]
public class EventSelector
{
    public EventScript Entrance => _entrance ??= AddressableManager.Instance.GetCached<EventScript>("Entrance");
    public EventScript Tutorial => _tutorial ??= AddressableManager.Instance.GetCached<EventScript>("Tutorial");



    private string StairKey
    {
#if DEMO_BUILD
        get => "DemoStair";
#else
    get => "Stair";
#endif
    }
    private string BossClear
    {
#if DEMO_BUILD
        get => "FirstBossEventClearDemo";
#else
        get => "FirstBossEventClear";
#endif
    }

    public EventScript Stair => _stair ??= AddressableManager.Instance.GetCached<EventScript>(StairKey);

    public EventScript Heal => _heal ??= AddressableManager.Instance.GetCached<EventScript>("HealEvent");
    public EventScript Save => _save ??= AddressableManager.Instance.GetCached<EventScript>("Save");
    public EventScript Bank => _bank ??= AddressableManager.Instance.GetCached<EventScript>("Bank");
    public EventScript Reinforce => _reinforce ??= AddressableManager.Instance.GetCached<EventScript>("Reinforce");
    public EventScript LastBoss => _lastBoss ??= AddressableManager.Instance.GetCached<EventScript>("LastBossEvent");
    public EventScript FirstBoss => _firstBoss ??= AddressableManager.Instance.GetCached<EventScript>("FirstBossEvent");
    public EventScript SecondBoss => _secondBoss ??= AddressableManager.Instance.GetCached<EventScript>("SecondBossEvent");
    public EventScript SecondBoss2 => _secondBoss2 ??= AddressableManager.Instance.GetCached<EventScript>("SecondBossEvent2");

    public EventScript LastBossClear => _lastBossClear ??= AddressableManager.Instance.GetCached<EventScript>("LastBossEventClear");
    public EventScript FirstBossClear => _firstBossClear ??= AddressableManager.Instance.GetCached<EventScript>(BossClear);
    public EventScript SecondBossClear => _secondBossClear ??= AddressableManager.Instance.GetCached<EventScript>("SecondBossEventClear");




    public EventScript Ambush => _ambush ??= AddressableManager.Instance.GetCached<EventScript>("Ambush");

    public EventScript Stash => _stash ??= AddressableManager.Instance.GetCached<EventScript>("Stash");
    
    public EventScript StartAgain => _startAgain ??= AddressableManager.Instance.GetCached<EventScript>("StartAgain");

    public EventScript Engraving => _engraving ??= AddressableManager.Instance.GetCached<EventScript>("Engraving");

    private EventScript _tutorial;
    private EventScript _stair;
    private EventScript _heal;
    private EventScript _save;
    private EventScript _bank;
    private EventScript _reinforce;


    private EventScript _lastBoss;
    private EventScript _firstBoss;
    private EventScript _secondBoss;
    private EventScript _secondBoss2;

    private EventScript _firstBossClear;
    private EventScript _secondBossClear;
    private EventScript _lastBossClear;

    private EventScript _entrance;
    private EventScript _ambush;
    private EventScript _stash;
    private EventScript _startAgain;
    private EventScript _engraving;


    private EventList _randomEvents;
    public EventList randomEvents => _randomEvents ??= AddressableManager.Instance.GetCached<EventList>("EventList");

    public List<EventScript> UnusedEvents = new List<EventScript>();
    public List<EventScript> UsedEvents = new List<EventScript>();

    public void EventSetup()
    {
        foreach (var eventScript in randomEvents.Events)
        {
            UnusedEvents.Add(eventScript);
        }
    }

    public void EventSetup(List<int> usedEvents)
    {
        foreach (var eventScript in randomEvents.Events)
        {
            if (usedEvents.Contains(eventScript.EventNumber))
            {
                UsedEvents.Add(eventScript);
            }
            else
            {
                UnusedEvents.Add(eventScript);
            }
        }
    }
    



    public EventScript RandomEvent()
    {
        int input = Utils.GetRandomIndex(0, 200);

        if (input <= 1) return Save;
        if (input <= 5) return Engraving;
        if (input <= 15) return Bank;
        if (input <= 20) return Reinforce;

        List<EventScript> tempList = PossibleEvent(StageEvent(StageManager.Instance.floorSystem.FloorNumber));

        if (tempList.Count == 0)
        {
            Debug.Log("eventNull");

            if (input <= 140) return Bank;
            if (input <= 180) return Reinforce;
            if (input <= 200) return Engraving;
        }

        EventScript temp = tempList[Utils.GetRandomIndex(0, tempList.Count)];

        if (temp.disposable)
        {
            UnusedEvents.Remove(temp);
            UsedEvents.Add(temp);
        }
        else
        {

        }


        


        return temp;
    }
    
    public List<EventScript> StageEvent(int stage)
    {
        List<EventScript> tempList = new List<EventScript>();

        foreach (var script in UnusedEvents)
        {
            if (script.phase[stage])
            {
                tempList.Add(script);
            }
        }

        return tempList;
    }

    public List<EventScript> PossibleEvent(List<EventScript> list)
    {
        List<EventScript> tempList = new List<EventScript>();

        foreach (var script in list)
        {
            if (script.Condition == null)
            {
                tempList.Add(script);
                continue;
            }

            if (script.Condition.All(events => events.Key.If() && events.Key.If(events.Value) && events.Key.If(events.Value, PlayerManager.Instance.pStructure)))
            {
                tempList.Add(script);
            }
        }

        return tempList;
    }

}


[System.Serializable]
public class ItemSelector
{
    public ItemList itemList;

    public BasicItem GetItem()
    {
        return itemList.items[0];
    }
}


[System.Serializable]
public class EnemySelector
{
    private EnemyProperties _properties;
    public EnemyProperties properties => _properties ??= AddressableManager.Instance.GetCached<EnemyProperties>("EnemyProperties");

    //public EnemyList[] selectedEnemyList;

    public string[] enemyListKey;

    EnemyList[] QueueList;

    public int StageLevel = 0;

    public List<int> RemovedGroup = new List<int>();

    ValueTable table;

    int difficulty;

#if UNITY_EDITOR
    public EnemyGroup testGroup;
    public bool isTestMode;
#endif
    public void Setup(int difficulty)
    {
        this.difficulty = difficulty;

        table = AddressableManager.Instance.GetCached<ValueTable>($"ValueTable{difficulty}");

        EnemyList[] temp = new EnemyList[4];

        for (int i = 0; i < 4; i++)
        {
            temp[i] = AddressableManager.Instance.GetCached<EnemyList>(enemyListKey[i]);
        }

        QueueList = new EnemyList[temp.Length];

        for (int i = 0; i < temp.Length; i++)
        {
            QueueList[i] = new EnemyList();
            QueueList[i].enemyProperties = new List<EnemyGroup>(temp[i].enemyProperties); // 리스트를 새롭게 생성하여 복사
        }
    }

    public void RemoveGroup(List<int> UsedGroups)
    {
        for (int i = 0; i < QueueList.Length; i++)
        {
            QueueList[i].enemyProperties = QueueList[i].enemyProperties
                .Where(group => !UsedGroups.Contains(group.groupID))
                .ToList();
        }
    }


    public EnemyRow[] GetGroup(int floor, int hadesCount)
    {

#if UNITY_EDITOR
        if (isTestMode)
        {
            return testGroup.enemyGrids;
        }
#endif

        if (Utils.Random(0.85f))
        {
            return EnemyGroup(floor, hadesCount);
        }
        else
        {
            return SelectedEnemyGroup(floor, hadesCount);
        }
    }

    EnemyGroup CapturedGroup;
    EnemyList temp;
    bool isSelected;


    float GetDifficultyCoefficient(int difficulty)
    {
        switch (difficulty)
        {
            case 0: return 0.5f;
            case 1: return 0.75f;
            case 2: return 1f;
            case 3: return 1.25f;
            case 4: return 1.5f;
            case 5: return 2f;
            default: return 1f; // 기본값 (예외 처리)
        }
    }

    int DifficultyCounter(int floor, int hadesCount)
    {



        int temp = (int)(((floor * 2) + 1) * hadesCount * GetDifficultyCoefficient(difficulty));

        return temp;
    }

    public EnemyRow[] SelectedEnemyGroup(int floor, int hadesCount)
    {
        temp = QueueList[floor];

        int tempCount = hadesCount * ((floor * 3) + 2) + DifficultyCounter(floor, hadesCount);


        int margin = table.FloorValue[floor].value[StageLevel] + tempCount;

        margin = (int)(margin * 0.9);

        Debug.Log($"SelectMargin : {margin}");

        //EnemyRow[] tempGroup = GetSelectedEnemy(temp, margin);
        EnemyGroup tempGroup = GetSelectedEnemy(temp, margin);

        if (tempGroup == null)
        {
            return EnemyGroup(floor, hadesCount);
        }

        CapturedGroup = tempGroup;
        isSelected = true;

        return tempGroup.enemyGrids;

    }

    public void RemoveGroup()
    {
        if (isSelected)
        {
            temp.enemyProperties.Remove(CapturedGroup);
            RemovedGroup.Add(CapturedGroup.groupID);

            isSelected = false;
        }

    }

    public EnemyRow[] EnemyGroup(int floor, int hadesCount)
    {
        hadesCount = hadesCount * ((floor * 3) + 2) + DifficultyCounter(floor, hadesCount);


        int margin = table.FloorValue[floor].value[StageLevel] + hadesCount;

        Debug.Log($"RandomMargin : {margin}");

        switch (floor)
        {
            case 0:
                switch (StageLevel)
                {
                    case 0: return GetRandomEnemy(margin, 1, 2);
                    case 1: return GetRandomEnemy(margin, 1, 2, 3);
                    case 2: return GetRandomEnemy(margin, 1, 2, 3, 4);
                    case 3: return GetRandomEnemy(margin, 2, 3, 4);
                    default:
#if DEMO_BUILD
                        return GetRandomEnemy(margin, 3, 4, 5);
#else
                        return GetRandomEnemy(margin, 3, 4);
#endif
                        
                }

            case 1:
                switch (StageLevel)
                {
                    case 0: return GetRandomEnemy(margin, 4, 5);
                    case 1: return GetRandomEnemy(margin, 4, 5, 6);
                    case 2: return GetRandomEnemy(margin, 4, 5, 6, 7);
                    case 3: return GetRandomEnemy(margin, 5, 6, 7);
                    default: return GetRandomEnemy(margin, 6, 7);
                }

            case 2:
                switch (StageLevel)
                {
                    case 0: return GetRandomEnemy(margin, 7, 8);
                    case 1: return GetRandomEnemy(margin, 7, 8, 9);
                    case 2: return GetRandomEnemy(margin, 7, 8, 9, 10);
                    case 3: return GetRandomEnemy(margin, 8, 9, 10);
                    default: return GetRandomEnemy(margin, 9, 10);
                }

            case 3:
                switch (StageLevel)
                {
                    case 0: return GetRandomEnemy(margin, 9, 10);
                    case 1: return GetRandomEnemy(margin, 9, 10);
                    case 2: return GetRandomEnemy(margin, 9, 10);
                    case 3: return GetRandomEnemy(margin, 9, 10);
                    default: return GetRandomEnemy(margin, 9, 10);
                }
        }
        return null;
    }


    public List<EnemyProperty> TierEnemy(int tier)
    {
        List<EnemyProperty> list = new List<EnemyProperty>();

        foreach (var enemy in properties.enemyProperty)
        {
            if (enemy.tier == tier)
            {
                if(enemy.isCatchable)
                {
                    list.Add(enemy);
                }
            }
        }

        return list;
    }

    public EnemyProperty Getter(List<EnemyProperty> list, Position pos, int maxValue, int currentFieldCount)
    {
        // 해당 position의 몬스터만 필터링
        List<EnemyProperty> filteredList = list.Where(enemy => (enemy.position == pos || enemy.position == Position.none) && enemy.Value <= maxValue && (enemy.condition == null || currentFieldCount >= enemy.condition.minimumFieldNumber)).ToList();

        // 필터링된 리스트에 요소가 없으면 null 반환
        if (filteredList.Count == 0)
        {
            return null;
        }

        // 무작위 인덱스 선택하여 해당 EnemyProperty 반환
        int randomIndex = Utils.GetRandomIndex(0, filteredList.Count);

        return filteredList[randomIndex];
    }

    public EnemyGroup GetSelectedEnemy(EnemyList list, int margin)
    {
        float lowerRatio = 0.8f;
        float upperRatio = 1f;

        int lowerBound = (int)(margin * lowerRatio);
        int upperBound = (int)(margin * upperRatio);

        //EnemyRow[] selectedRow = null;
        EnemyGroup selectedRow = null;
        int maxMargin = 0;

        if (list.enemyProperties == null)
        {
            return selectedRow;
        }

        foreach (var group in list.enemyProperties)
        {
            int groupMargin = group.GetMargin();

            // groupMargin이 lowerBound 이상, upperBound 이하이며, maxMargin보다 클 경우
            if (groupMargin >= lowerBound && groupMargin <= upperBound && groupMargin > maxMargin)
            {
                maxMargin = groupMargin;
                selectedRow = group;
            }
        }

        return selectedRow;
    }


    public EnemyRow[] GetRandomEnemy(int margin, int tier0, int tier1 = -1, int tier2 = -1, int tier3 = -1, int tier4 = -1, int tier5 = -1)
    {
        List<EnemyProperty> temp = new List<EnemyProperty>();

        temp.AddRange(TierEnemy(tier0));
        if (tier1 != -1) temp.AddRange(TierEnemy(tier1));
        if (tier2 != -1) temp.AddRange(TierEnemy(tier2));
        if (tier3 != -1) temp.AddRange(TierEnemy(tier3));
        if (tier4 != -1) temp.AddRange(TierEnemy(tier4));
        if (tier5 != -1) temp.AddRange(TierEnemy(tier5));

        List<(int, int)> cellPositions = new List<(int, int)>
    {
        (0,0), (0,1), (0,2), (1,0), (1,1), (1,2), (1,3),
        (2,0), (2,1), (2,2), (3,0), (3,1), (3,2), (3,3)
    };

        System.Random rng = new System.Random();
        cellPositions = cellPositions.OrderBy(x => rng.Next()).ToList();

        // 적을 배치할 2차원 배열 (4x4)
        EnemyRow[] group = new EnemyRow[4]
        {
            new EnemyRow { enemies = new EnemyProperty[3] },
        new EnemyRow { enemies = new EnemyProperty[4] },
        new EnemyRow { enemies = new EnemyProperty[3] },
        new EnemyRow { enemies = new EnemyProperty[4] }
        };

        foreach (var cell in cellPositions)
        {
            EnemyProperty enemy = null;

            int currentFieldCount = group.Sum(row => row.enemies.Count(e => e != null));

            if (cell.Item1 == 0 || cell.Item1 == 1)  // Front 포지션
            {
                enemy = Getter(temp, Position.front, margin, currentFieldCount);
            }
            else if (cell.Item1 == 2 || cell.Item1 == 3)  // Back 포지션
            {
                enemy = Getter(temp, Position.back, margin, currentFieldCount);
            }

            //Debug.Log("margin is " + margin);

            if (enemy != null)
            {
                group[cell.Item1].enemies[cell.Item2] = enemy;
                margin -= enemy.Value;
            }

            if (margin <= 0)
            {
                break;
            }
        }

        return group;
    }

}


[System.Serializable]
public class FloorSystem
{
    [SerializeField] TextMeshProUGUI[] Floors;

    //int floorType;
    int floorNumber;
    public int FloorNumber
    {
        get { return floorNumber; }
    }


    public void SetUp(int floor)
    {
        floorNumber = floor;
        SetUp();
    }

    public void SetUp()
    {
        int floorTypeNumber = floorNumber;
        if (!StageManager.Instance.IsTutorial())
        {
            if (floorTypeNumber == 2)
            {
                floorTypeNumber += 1;
            }

            if (floorTypeNumber == 1)
            {
                floorTypeNumber += StageManager.Instance.floorType;
            }
        }

        foreach (var floor in Floors)
        {
            if (StageManager.Instance.IsTutorial())
            {
                floor.text = LocalizationManager.GetLocalizedText($"TutorialFloorName-{floorTypeNumber}F");
            }
            else
            {
                floor.text = LocalizationManager.GetLocalizedText($"FloorName-{floorTypeNumber}F");
            }
        }
    }

    public void UpStair()
    {
        if (FloorNumber < 3)
        {
            floorNumber++;
            SetUp();
        }
    }
}

public class ActiveInformation
{
    public int heroSkillKillCount;
    public int heroSkillUseCount;


    public int activeStack;

    public int activeShieldStack;

    public int activeKillStack;
}