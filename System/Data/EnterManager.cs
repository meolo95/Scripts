using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using System;
using System.Collections;
using DG.Tweening;
using static UnityEngine.EventSystems.EventTrigger;
using Unity.Collections.LowLevel.Unsafe;
using System.Linq;
using UnityEngine.UI;

public enum CurrentPack { none, Card, Relic, Enemy}

public class EnterManager : Resource
{
    public UIBasic EnterPanel;


    public GameObject ExitPanel;
    public GameObject Closer;

    public CardPanelManager cardPanelManager;
    public RelicPanelManager relicPanelManager;
    public EnemyPanelManager enemyPanelManager;
    public UIBasic back;

    public ButtonControl bControl;

    public event Action ButtonClick;

    public CurrentPack currentPack;
    
    public bool InGame;

    public UIBasic CardView;
    public UIBasic RelicView;
    public UIBasic EnemyView;

    public ShowCards cardPanel;


    //public ShowRelics relicPanel;
    public RelicViewController relicViewer;


    public ShowEnemy enemyPanel;

    public TogglePanel togglePanel;
    public CardPanelManager sideCard;
    public RelicPanelManager sideRelic;
    public EnemyPanelManager sideEnemy;

    public TarkovInventory inventory;

    public RecordPanel recordPanel;
    public Recorder recorder;

    public UnlockPanel unlockPanel;


    public StartInfo startInfo = new StartInfo();


    public void Setup()
    {
        ResetLO();
        maxCapacity = 25;
        cardPanelManager.AwakeSetUp();
        relicPanelManager.AwakeSetUp();
        enemyPanelManager.AwakeSetUp();

        sideCard.AwakeSetUp();
        sideRelic.AwakeSetUp();
        sideEnemy.AwakeSetUp();

        bControl.SetUp();


        SetTutorialToggle();
        SetAutoRelicToggle();
        SetAutoMovingToggle();
        SetSkipNodeToggle();
        SetSpeedNodeToggle();

        relicViewer.InitOnly();

    }

#if UNITY_EDITOR

    public Relics relics;

#endif


    private void Update()
    {
#if UNITY_EDITOR

        if (Input.GetKeyDown(KeyCode.X))
        {
            recorder.playTime = 3600f;
        }
        if (Input.GetKeyDown(KeyCode.Z))
        {
            LO.progresser.SetUnlockLevel(0);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (relics != null)
            {
                LoadOutManager.Instance.OwnRelics.Add(Instantiate(relics));
            }

        }

#endif
    }

    public void CloserUpDown(bool check)
    {
        Closer.SetActive(check);
    }

    public void RemoveLO()
    {
        foreach (var load in loadOut.CardList)
        {
            LO.OwnCards.Remove(load);
        }

        foreach (var load in loadOut.RelicList)
        {
            LO.OwnRelics.Remove(load);
        }
        foreach (var load in loadOut.ItemList)
        {
            LO.OwnItems.Remove(load);
        }
        foreach (var load in loadOut.EnemyList)
        {
            LO.OwnEnemy.Remove(load);
        }
        LO.OutSave();
    }

    public void GameStart()
    {
        if (LO.progresser.GetTutorialFloor() == 2)
        {
            RemoveLO();
        }

        //isSaved = false;
        startInfo.isSaved = false;
        AllOff();
        OpenStart(false, 0f);
        EnterPanelHide();
        InGame = true;
        CloserUpDown(true);
        LoadingScene.LoadScene("BattleScene");
    }

    //public bool isSaved;
    public void SaveStart()
    {
        //isSaved = true;
        startInfo.isSaved = true;
        AllOff();
        OpenStart(false, 0f);
        EnterPanelHide();
        InGame = true;
        CloserUpDown(true);
        LoadingScene.LoadScene("BattleScene");
    }


    public void EnterTheTarkov()
    {
        if (LO.progresser.GetTutorialFloor() == 2)
        {
            foreach (var load in loadOut.CardList)
                StageManager.Instance.AddOrigin(load);

            foreach (var load in loadOut.RelicList)
                StageManager.Instance.AddOrigin(load);

            foreach (var load in loadOut.ItemList)
                InventoryManager.Instance.GetItem(load);

            foreach (var load in loadOut.EnemyList)
                StageManager.Instance.AddOrigin(load);
        }

        ResetLO();
        CloserUpDown(false);
    }


    //bool isTutorial;

    public void TarkovClick()
    {
        if (loadOut.isStash)
        {
            Debug.Log("Stash");
            Stash();
        }
        else
        {
            EscapeTarkov();
        }
    }

    public void EscapeTarkov()
    {
        startInfo.isTutorial = false;


        if (LO.progresser.GetTutorialFloor() != 2)
        {
            int nextFloor = LO.progresser.GetTutorialFloor() + 1;
            LO.progresser.SetTutorialFloor(nextFloor);
            ForceTurnOffTutorialToggle();

            if (LO.progresser.IsFirstPlay())
            {

                LoadOutManager.Instance.Save(
                    loadOut.CardList, loadOut.RelicList, loadOut.ItemList, loadOut.EnemyList
                );

                startInfo.isTutorial = true;
            }
            else
            {
                startInfo.isTutorial = true;
            }
        }
        else
        {
            LoadOutManager.Instance.Save(
                loadOut.CardList, loadOut.RelicList, loadOut.ItemList, loadOut.EnemyList
            );
        }

        LO.progresser.MarkFirstPlayDone();

        ResetLO();
        ObjectPool.Instance.PushAll();
        AllOff();
        inventory.SetOff();
    }

    public void Stash()
    {
        LoadOutManager.Instance.Save(
                loadOut.CardList, loadOut.RelicList, loadOut.ItemList, loadOut.EnemyList
            );

        StageManager.Instance.StashLose(loadOut.CardList, loadOut.RelicList, loadOut.EnemyList);

        ResetLO();
        inventory.SetOff(true);
        IngameUIManager.Instance.Block(false);
    }

    public VillageControl village;
    public void SetLockVillage()
    {
        village.SetLockVillage(LO.progresser);
    }

    bool isUnlocked = false;
    public void OpenUnlock()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.AppendCallback(() => unlockPanel.Setup(LO.progresser));
        sequence.AppendCallback(() => unlockPanel.panelUI.Open(0f, 0f, 0.4f));
        sequence.AppendInterval(0.5f);
        sequence.AppendCallback(() => unlockPanel.UpdateUnlockUI(LO.progresser));

        isUnlocked = true;
    }


    public void OpenResult(bool isVictory)
    {
        SaveSystem.Instance.DeleteSave();

        Sequence sequence = DOTween.Sequence();
        ToolTipManager.Instance.HideAllTooltip();
        sequence.AppendCallback(() => recordPanel.Erase());
        sequence.AppendCallback(() => recordPanel.panelUI.Open(0f, 0f, 0.4f));
        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() => recordPanel.StartTyping(recorder, isVictory));
        sequence.AppendInterval(2f);
        sequence.AppendCallback(() => recordPanel.button.Open(0f, -300f, 0.5f));
    }

    public UIBasic startPanelUI;
    public StartPanel startPanel;
    public void OpenStart(bool check, float ocTime = 0.5f)
    {
        if (check)
        {
            startPanelUI.Open(0f, 0f, 0.5f);

            if (LO.progresser.GetTutorialFloor() != 2)
            {
                currentPlayerIndex = 0;
                startPanel.OpenNew(startInfo, LO.progresser.GetUnlockLevel(), true);
                return;
            }


            if (SaveSystem.Instance.IsSaved())
            {
                startPanel.OpenSave(SaveSystem.Instance.SavedData());
            }
            else
            {
                currentPlayerIndex = 0;
                startPanel.OpenNew(startInfo, LO.progresser.GetUnlockLevel());
            }
        }
        else
        {
            startPanelUI.Close(0f, 0f, ocTime);
        }
    }

    public int currentPlayerIndex = 0;

    public void SetPlayerIndex(int input)
    {
        int unlockLevel = LO.progresser.GetUnlockLevel();

        // unlockLevel이 허용하는 범위 확인
        if (input > unlockLevel - 1)
        {
            // 허용되지 않는 경우 조기 종료
            Debug.LogWarning($"해당 캐릭터({input})는 현재 UnlockLevel({unlockLevel})에서 잠금 상태입니다.");
            return;
        }

        currentPlayerIndex = input;
        startPanel.OpenCharacter(currentPlayerIndex);
    }

    public void NewOpen()
    {
        SaveSystem.Instance.DeleteSave();
        currentPlayerIndex = 0;
        startPanel.OpenNew(startInfo, LO.progresser.GetUnlockLevel());
    }
    


    public UIBasic defeatPanel;
    public void DefeatPanelOn()
    {
        //defeatPanel.Open(0f, 0f, 1f);

        LoadOutManager.Instance.enterM.SetGameEnd(true);

        OpenResult(false);
    }


    public void ResultAfter()
    {

        if (recorder.IsUnlockable() || startInfo.isTutorial)
        {
            if (LO.progresser.IncreaseUnlockLevel())
            {
                recordPanel.panelUI.Close(0.5f);
                OpenUnlock();
                return;
            }
        }

        GameOver();
    }


    public void GameOver()
    {
        startInfo.isTutorial = false;
        LoadOutManager.Instance.enterM.SetGameEnd(false);
        CloserUpDown(true);
        recordPanel.panelUI.Close(0f);
        unlockPanel.panelUI.Close(0f);
        ResetLO();
        ObjectPool.Instance.PushAll();
        AllOff();
        InGame = false;
        bool capture = isUnlocked;
        //CloserUpDown(true);
        //defeatPanel.gameObject.SetActive(false);
        sequence = DOTween.Sequence();
        sequence.AppendCallback(() => defeatPanel.Close(0f));
        sequence.AppendInterval(0.1f);
        sequence.AppendCallback(() =>
        LoadingScene.LoadScene("MenuScene"));
        SceneTransition.OnSceneLoaded = () =>
        {
            MenuUIManager.Instance.MenuActive(capture);

            
        };
        isUnlocked = false;
    }

    public void GameOff()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif

    }

    public void SetDifficulty(int input)
    {
        startInfo.Difficulty += input;

        startPanel.SetDifficulty(startInfo.difficulty);
    }

    public void SidePanelOn(int input)
    {
        togglePanel.OpenPanel(0f, 300f, 0.7f, input);
    }

    public UIBasic SettingPanel;
    public GameObject giveUpButton;
    public GameObject menuOutButton;

    [SerializeField] private Toggle tutorialToggle;
    [SerializeField] private Toggle relicToggle;
    [SerializeField] private Toggle movingToggle;
    [SerializeField] private Toggle skipToggle;
    [SerializeField] private Toggle speedToggle;

    public GameObject tutorialGem;

    [SerializeField] UIBasic TRUBack;

    public void SetGameEnd(bool check)
    {
        if(check)
        {
            TRUBack.Open(0f, 0f, 0.5f);
        }
        else
        {
            TRUBack.Close(0f, 0f, 0.5f);
        }
    }

    public void TutorialToggleOnOff()
    {
        if (LO.progresser.IsFirstPlay())
        {
            tutorialToggle.gameObject.SetActive(false);
        }
        else
        {
            tutorialToggle.gameObject.SetActive(true);
        }
    }

    public void ForceTurnOffTutorialToggle()
    {
        tutorialToggle.isOn = false;
        OnTutorialToggleChanged(false);
    }

    public void SetTutorialToggle()
    {
        int tutorialFlag = LO.progresser.GetTutorialFloor();
        tutorialToggle.isOn = (tutorialFlag != 2);

        tutorialToggle.onValueChanged.AddListener(OnTutorialToggleChanged);

        tutorialGem.gameObject.SetActive(tutorialToggle.isOn);
    }

    private void OnTutorialToggleChanged(bool isOn)
    {
        LO.progresser.SetTutorialFloor(isOn ? 0 : 2);
        tutorialGem.gameObject.SetActive(isOn);
    }



    public void SetAutoRelicToggle()
    {
        int isAutoRelic = PlayerPrefs.GetInt("AutoRelicUse", 1);
        relicToggle.isOn = (isAutoRelic == 1);
        relicToggle.onValueChanged.AddListener(OnRelicToggleChanged);
    }
    private void OnRelicToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt("AutoRelicUse", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetAutoMovingToggle()
    {
        int isAutoMoving = PlayerPrefs.GetInt("AutoMoving", 0); // 기본값 1 (켜짐)
        movingToggle.isOn = (isAutoMoving == 1);
        movingToggle.onValueChanged.AddListener(OnMovingToggleChanged);
    }

    private void OnMovingToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt("AutoMoving", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }
    

    public void SetSkipNodeToggle()
    {
        int isSkipNode = PlayerPrefs.GetInt("NodeSkipping", 0);
        skipToggle.isOn = (isSkipNode == 1);
        skipToggle.onValueChanged.AddListener(OnSkipToggleChanged);
    }

    private void OnSkipToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt("NodeSkipping", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetSpeedNodeToggle()
    {
        int isSpeedNode = PlayerPrefs.GetInt("SetSpeed", 0);
        speedToggle.isOn = (isSpeedNode == 1);
        speedToggle.onValueChanged.AddListener(OnSpeedToggleChanged);

        SpeedManager.Instance.LoadSpeedFromPrefs();
    }

    private void OnSpeedToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt("SetSpeed", isOn ? 1 : 0);
        PlayerPrefs.Save();

        if (isOn)
            SpeedManager.Instance.SetSpeed(2f); // 토글 켜면 2배속
        else
            SpeedManager.Instance.SetSpeed(1f); // 토글 끄면 1배속
    }


    public SettingPanel setting;

    public void SettingOn()
    {
        if (SettingPanel.IsOn)
        {
            if (!InGame)
            {
                EnterPanelShow();
                giveUpButton.SetActive(false);
                menuOutButton.SetActive(false);
            }
            {
                tutorialToggle.gameObject.SetActive(false);
            }

            SettingPanel.Close(0f);
        }
        else
        {
            if (!InGame)
            {
                EnterPanelHide();
                giveUpButton.SetActive(false);
                menuOutButton.SetActive(false);
                //tutorialToggle.gameObject.SetActive(true);
                TutorialToggleOnOff();

                setting.OnSetting();
            }
            else
            {
                giveUpButton.SetActive(true);

                if (LO.progresser.GetTutorialFloor() == 2)
                {
                    menuOutButton.SetActive(true);
                }

                tutorialToggle.gameObject.SetActive(false);
                setting.OnSetting();
            }

            SettingPanel.Open(0f, 0f, 0.3f);
        }
    }
    
    public void GiveUp()
    {
        if (InGame)
        {
            if (PlayerManager.Instance != null)
            {
                PlayerManager.Instance.GiveUp();
            }
            SettingOn();
        }
    }

    public void MenuOut()
    {
        if (InGame)
        {
            SettingOn();
            GameOver();
        }
    }


    Sequence sequence;
    public void DelayCamPanel(int i)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        sequence = DOTween.Sequence();

        switch (i)
        {

            case -1:
                if (startPanelUI.IsOn)
                {
                    AudioManager.Instance.Play("MenuOut");
                    sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(0f, -20f, -10f), 1f));
                    sequence.AppendCallback(() => OpenStart(false));
                    sequence.AppendInterval(1f);
                    sequence.AppendCallback(() => EnterPanelShow());
                }
                else
                {
                    AudioManager.Instance.Play("TreeWind");
                    EnterPanelHide();
                    //MenuUIManager.Instance.Back.Open(0f, 0f, 1f);
                    sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(2.2f, -17.4f, -7f), 1f));
                    sequence.AppendInterval(0.5f);
                    //sequence.AppendCallback(() => MenuUIManager.Instance.Back.Close(0f));
                    //sequence.AppendCallback(() => GameStart());
                    sequence.AppendCallback(() => OpenStart(true));
                }

                break;


            case 0:
                if (!cardPanelManager.IsOn)
                {
                    EnterPanelHide();

                    AudioManager.Instance.Play("Storage");

                    sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(-3.8f, -22f, -5f), 1f));
                    sequence.AppendCallback(() => MenuCamera.Instance.ColorGrading(-80f, 1f));
                    sequence.AppendInterval(0.5f);
                    sequence.AppendCallback(() => CardPanelOn());
                }
                else
                {
                    AudioManager.Instance.Play("MenuOut");


                    sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(0f, -20f, -10f), 1f));
                    sequence.AppendCallback(() => MenuCamera.Instance.ColorGrading(0f, 1f));
                    sequence.AppendCallback(() => CardPanelOn());
                    sequence.AppendInterval(1f);
                    sequence.AppendCallback(() => EnterPanelShow());
                }
                break;

            case 1:
                if (!relicPanelManager.IsOn)
                {
                    EnterPanelHide();

                    AudioManager.Instance.Play("Blacksmith");

                    sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(-1.5f, -22f, -3f), 1f));
                    sequence.AppendCallback(() => MenuCamera.Instance.ColorGrading(-80f, 1f));
                    sequence.AppendInterval(0.5f);
                    sequence.AppendCallback(() => RelicPanelOn());
                }
                else
                {
                    AudioManager.Instance.Play("MenuOut");

                    sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(0f, -20f, -10f), 1f));
                    sequence.AppendCallback(() => MenuCamera.Instance.ColorGrading(0f, 1f));
                    sequence.AppendCallback(() => RelicPanelOn());
                    sequence.AppendInterval(1f);
                    sequence.AppendCallback(() => EnterPanelShow());

                }
                break;

            case 2:

                if (!MenuUIManager.Instance.dicOn)
                {
                    EnterPanelHide();

                    AudioManager.Instance.Play("Museum");

                    sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(2.6f, -21f, -4f), 1f));
                    sequence.AppendCallback(() => MenuCamera.Instance.ColorGrading(-80f, 1f));
                    sequence.AppendInterval(0.5f);
                    sequence.AppendCallback(() => MenuUIManager.Instance.MenuDicButtonOn());
                }
                else
                {
                    AudioManager.Instance.Play("MenuOut");

                    sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(0f, -20f, -10f), 1f));
                    sequence.AppendCallback(() => MenuCamera.Instance.ColorGrading(0f, 1f));
                    sequence.AppendCallback(() => MenuUIManager.Instance.MenuDicButtonOn());
                    sequence.AppendInterval(1f);
                    sequence.AppendCallback(() => EnterPanelShow());
                }

                break;

            case 3:
                if (!enemyPanelManager.IsOn)
                {
                    EnterPanelHide();

                    AudioManager.Instance.Play("Pub");

                    sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(3.7f, -22f, -5f), 1f));
                    sequence.AppendCallback(() => MenuCamera.Instance.ColorGrading(-80f, 1f));
                    sequence.AppendInterval(0.5f);
                    sequence.AppendCallback(() => EnemyPanelOn());
                }
                else
                {
                    AudioManager.Instance.Play("MenuOut");

                    sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(0f, -20f, -10f), 1f));
                    sequence.AppendCallback(() => MenuCamera.Instance.ColorGrading(0f, 1f));
                    sequence.AppendCallback(() => EnemyPanelOn());
                    sequence.AppendInterval(1f);
                    sequence.AppendCallback(() => EnterPanelShow());
                }
                break;
        }

        
    }



    public void CardPanelOn()
    {
        
        if (!cardPanelManager.IsOn)
        {
            ToggleReset(cardToggle, ref cardDivisionIndex);
            cardPanelManager.PanelOn();
            Enters.Open(0f, 0f, 0.7f);
            CardView.Open(600f, 0f, 0.7f);

            if (InGame)
            {
                ShowOn(StageManager.Instance.OriginBase());
            }
            else
            {
                ShowOn(LO.OwnCards);
            }
            bControl.CardOn();
            currentPack = CurrentPack.Card;

            RelicOff();
            EnemyOff();
        }
        else
        {
            cardPanelManager.PanelOff();
            Enters.Close(0f, 0f, 0.7f);
            CardView.Close(600f, 0f, 0.7f);
            currentPack = CurrentPack.none;

        }
        ButtonClick?.Invoke();
    }

    public void RelicPanelOn()
    {
        if (!relicPanelManager.IsOn)
        {
            ToggleReset(relicTierToggle, ref relicDivisionIndex);
            relicPanelManager.PanelOn();
            RelicEnters.Open(0f, 0f, 0.7f);
            RelicView.Open(600f, 0f, 0.7f);

            if (InGame)
            {
                RelicShow(RelicsManager.Instance.relics);
            }
            else
            {

                RelicShow(LO.OwnRelics);
            }
            bControl.RelicOn();

            currentPack = CurrentPack.Relic;

            CardOff();
            EnemyOff();
            
        }
        else
        {
            relicPanelManager.PanelOff();
            RelicEnters.Close(0f, 0f, 0.7f);
            RelicView.Close(600f, 0f, 0.7f);
            currentPack = CurrentPack.none;
        }
        ButtonClick?.Invoke();
    }

    public void EnemyPanelOn()
    {
        if (!enemyPanelManager.IsOn)
        {
            ToggleReset(enemyToggle, ref enemyDivisionIndex);
            enemyPanelManager.PanelOn();
            EnemyEnters.Open(0f, 0f, 0.7f);
            EnemyView.Open(600f, 0f, 0.7f);

            if (InGame)
            {
                EnemyShow(PlayerManager.Instance.AlliesProperty());
            }
            else
            {
                EnemyShow(LO.OwnEnemy);
            }
            bControl.EnemyOn();

            currentPack = CurrentPack.Enemy;

            RelicOff();
            CardOff();
        }
        else
        {
            enemyPanelManager.PanelOff();
            EnemyEnters.Close(0f, 0f, 0.7f);
            EnemyView.Close(600f, 0f, 0.7f);
            currentPack = CurrentPack.none;
        }
        ButtonClick?.Invoke();
    }


    void CardOff()
    {
        if (cardPanelManager.IsOn)
        {
            cardPanelManager.PanelOff();
            Enters.Close(600f, 0f, 0.7f);
        }
    }
    void RelicOff()
    {
        if (relicPanelManager.IsOn)
        {
            relicPanelManager.PanelOff();
            RelicEnters.Close(600f, 0f, 0.7f);
        }
    }
    void EnemyOff()
    {
        if (enemyPanelManager.IsOn)
        {
            enemyPanelManager.PanelOff();
            EnemyEnters.Close(600f, 0f, 0.7f);
        }
    }

    void AllOff()
    {
        CardOff();
        RelicOff();
        EnemyOff();

        cardPanelManager.AllOff();
        enemyPanelManager.AllOff();
        relicPanelManager.AllOff();

        sideCard.AllOff();
        sideEnemy.AllOff();
        sideRelic.AllOff();
    }


    public void EnterPanelShow()
    {

        if (!EnterPanel.IsOn)
        {
            EnterPanel.Open(0f, 200f, 0.7f);
            togglePanel.On();
            //back.Open(0f, 0f, 0.5f);
            //TutorialManager.Instance.AllBackOn(true, 2f);
        }
    }

    public void EnterPanelHide()
    {
        if (EnterPanel.IsOn)
        {
            EnterPanel.Close(0f, 200f, 0.7f);
            togglePanel.Off(); ;
            //back.Close(0f, 0f, 0.5f);
        }
    }


    public void UpdateUIRelic()
    {
        relicViewer.UpdateView();
    }

    


    public bool Pack(Property card, CardEscape ui)
    {
        if (loadOut.CardIn(card))
        {
            cardPanelManager.PanelSetup(card, ui);
            sideCard.PanelSetup(card, ui);

            Add();

            return true;
        }
        else
        {

            Add();

            return false;
        }
    }
    public bool Pack(EnemyProperty enemy, EnemyEscape ui)
    {
        if (loadOut.EnemyList.Count == 8)
        {
            return false;
        }

        if (loadOut.EnemyIn(enemy))
        {
            enemyPanelManager.PanelSetup(enemy, ui);
            sideEnemy.PanelSetup(enemy, ui);

            Add();

            return true;
        }
        else
        {

            Add();

            return false;
        }
    }

    public bool Pack(Relics relics, RelicsEscape ui)
    {

        if (loadOut.RelicIn(relics))
        {
            relicPanelManager.PanelSetup(relics, ui);
            sideRelic.PanelSetup(relics, ui);

            Add();

            return true;
        }
        else
        {
            Add();
            return false;
        }
    }


    public void UnPack(EnemyProperty enemy)
    {
        enemyPanelManager.PanelSetoff(enemy);
        sideEnemy.PanelSetoff(enemy);
        loadOut.EnemyOut(enemy);

        Add();
    }
    public void UnPack(Property card)
    {
        cardPanelManager.PanelSetoff(card);
        sideCard.PanelSetoff(card);
        loadOut.CardOut(card);

        Add();
    }
    public bool UnPack(Relics relic)
    {
        if (loadOut.RelicOut(relic))
        {
            relicPanelManager.PanelSetoff(relic);
            sideRelic.PanelSetoff(relic);
            Add();
            if (!InGame)
            {
                UpdateUIRelic();
            }
            return true;
        }
        else
        {
            Add();
            return false;
        }

            
    }

    public void UnPackAll()
    {
        //ResetLO();
    }



    #region Show

    public void ShowOn(List<Property> cards)
    {
        CardOn(cards);
        //SetBlack(cards);
    }

    public void SetBlack()
    {
        cardPanel.SetBlack(loadOut.CardList);
    }


    public void CardOn(List<Property> cards)
    {
        //cardPanel.SetOff();
        cardPanel.SetUp(cards, ClickType.OnLoad);
        cardPanel.SetSize(0.8f);
        //SetBlack();
    }

    public ToggleManage cardToggle;

    int cardDivisionIndex = -1;
    
    void ToggleReset(ToggleManage toggle, ref int index)
    {
        index = -1;
        toggle.ClickToggle(index);
    }

    public void DivisionPanel(int input)
    {
        if (cardDivisionIndex == input)
        {
            cardDivisionIndex = -1;
            cardToggle.ClickToggle(cardDivisionIndex);

            cardPanel.ReSetup(LO.OwnCards, ClickType.OnLoad);
            cardPanel.SetSize(0.8f);
            SetBlack();
        }
        else
        {
            cardDivisionIndex = input;
            cardToggle.ClickToggle(cardDivisionIndex);
            switch (input)
            {
                case 0:
                    cardPanel.Division(LO.OwnCards, ElementType.Normal, ClickType.OnLoad);
                    cardPanel.SetSize(0.8f);
                    SetBlack();
                    break;
                case 1:
                    cardPanel.Division(LO.OwnCards, ElementType.Fire, ClickType.OnLoad);
                    cardPanel.SetSize(0.8f);
                    SetBlack();
                    break;
                case 2:
                    cardPanel.Division(LO.OwnCards, ElementType.Water, ClickType.OnLoad);
                    cardPanel.SetSize(0.8f);
                    SetBlack();
                    break;
                case 4:
                    cardPanel.Division(LO.OwnCards, ElementType.Wind, ClickType.OnLoad);
                    cardPanel.SetSize(0.8f);
                    SetBlack();
                    break;
                case 3:
                    cardPanel.Division(LO.OwnCards, ElementType.Earth, ClickType.OnLoad);
                    cardPanel.SetSize(0.8f);
                    SetBlack();
                    break;
                case 5:
                    cardPanel.Division(LO.OwnCards, ElementType.Lightning, ClickType.OnLoad);
                    cardPanel.SetSize(0.8f);
                    SetBlack();
                    break;
            }
        }
    }


    public void RelicShow(List<Relics> relics)
    {
        //relicPanel.SetUp(relics, loadOut.RelicList);

        relicViewer.Setup(relics, loadOut.RelicList);
    }


    public ToggleManage relicTierToggle;


    public List<Relics> RelicsDivision(List<Relics> relics, int tier)
    {
        List<Relics> temp = relics.Where(p => p.Tier == tier).ToList();
        return temp;
    }

    int relicDivisionIndex = -1;

    public void DivisionRelicPanel(int input)
    {
        if (relicDivisionIndex == input)
        {
            relicDivisionIndex = -1;
            relicTierToggle.ClickToggle(enemyDivisionIndex);
            RelicShow(LO.OwnRelics);
        }
        else
        {
            relicDivisionIndex = input;
            relicTierToggle.ClickToggle(relicDivisionIndex - 1);
            RelicShow(RelicsDivision(LO.OwnRelics, input));
        }
    }





    public void EnemyShow(List<EnemyProperty> enemyProperties)
    {
        enemyPanel.Setup(enemyProperties, loadOut.EnemyList);
    }

    public List<EnemyProperty> EnemyDivision(List<EnemyProperty> enemyProperties, ElementType type)
    {
        List<EnemyProperty> temp = enemyProperties.Where(p => p.ElementType == type).ToList();
        return temp;
    }


    public ToggleManage enemyToggle;

    int enemyDivisionIndex = -1;

    public void DivisionEnemyPanel(int input)
    {
        if (enemyDivisionIndex == input)
        {
            enemyDivisionIndex = -1;
            enemyToggle.ClickToggle(enemyDivisionIndex);
            EnemyShow(LO.OwnEnemy);
        }
        else
        {
            enemyDivisionIndex = input;
            enemyToggle.ClickToggle(enemyDivisionIndex);
            switch (input)
            {
                case 0:
                    EnemyShow(EnemyDivision(LO.OwnEnemy, ElementType.Normal));
                    break;
                case 1:
                    EnemyShow(EnemyDivision(LO.OwnEnemy, ElementType.Fire));
                    break;
                case 2:
                    EnemyShow(EnemyDivision(LO.OwnEnemy, ElementType.Water));
                    break;
                case 4:
                    EnemyShow(EnemyDivision(LO.OwnEnemy, ElementType.Wind));
                    break;
                case 3:
                    EnemyShow(EnemyDivision(LO.OwnEnemy, ElementType.Earth));
                    break;
                case 5:
                    EnemyShow(EnemyDivision(LO.OwnEnemy, ElementType.Lightning));
                    break;
            }
        }

    }

    #endregion
}


[System.Serializable]
public class ButtonControl
{
    public UIBasic CardButton;
    public UIBasic RelicButton;
    public UIBasic EnemyButton;

    Vector2 originPos;
    Vector2 secondPos;
    Vector2 thirdPos;

    

    public void SetUp()
    {
        originPos = CardButton.rectTransform.anchoredPosition;
        secondPos = RelicButton.rectTransform.anchoredPosition;
        thirdPos = EnemyButton.rectTransform.anchoredPosition;
    }

    public void CardOn()
    {
        CardButton.Move(originPos.x, originPos.y, 0.5f);
        RelicButton.Move(secondPos.x, secondPos.y, 0.5f);
        EnemyButton.Move(thirdPos.x, thirdPos.y, 0.5f);
    }

    public void RelicOn()
    {
        RelicButton.Move(originPos.x, originPos.y, 0.5f);
        EnemyButton.Move(secondPos.x, secondPos.y, 0.5f);
        CardButton.Move(thirdPos.x, thirdPos.y, 0.5f);
    }
    public void EnemyOn()
    {
        EnemyButton.Move(originPos.x, originPos.y, 0.5f);
        CardButton.Move(secondPos.x, secondPos.y, 0.5f);
        RelicButton.Move(thirdPos.x, thirdPos.y, 0.5f);
    }
}


public class StartInfo
{
    public bool isTutorial;
    public bool isSaved;
    public int difficulty;

    public int Difficulty
    {
        get { return difficulty; }
        set 
        { 
            difficulty = value;
            if (difficulty < 0)
            {
                difficulty = 5;
            }

            if (difficulty > 5)
            {
                difficulty = 0;
            }
        }
    }
    //public int heroType;
}