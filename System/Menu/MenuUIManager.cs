using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;
using DG.Tweening;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public interface UIPRI
{
}

public enum CurrentPanel { none, Pack, Cards, Relics, Enemys, Dictionary, Statistic, Settings, Es}

public class MenuUIManager : MonoBehaviour
{
    public static MenuUIManager Instance;
    public LoadOutManager LO;
    public EnterManager Enter;


    public event Action MenuClick;

    public ProgressUI progressUI;



    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(Instance);
        }
        

    }

    private void Start()
    {
        LO = LoadOutManager.Instance;
        LO.enterM.CloserUpDown(false);

        AudioManager.Instance.SceneBackground("MainTheme");

        Setup();

        if (SceneTransition.OnSceneLoaded != null)
        {
            SceneTransition.OnSceneLoaded.Invoke();
            SceneTransition.OnSceneLoaded = null; // 재사용 방지
        }
    }

    public void Setup()
    {
        fullCardList = LO.propertySO.GetProperties();

        CacheOwnedCollections();
        FirstSet();
        progressUI.UpdateUI();
        enlargeCard.AddSetup(ClickType.None);
        EnlargeCard = enlargeCard.GetCardIndex(0);
        EnforcedCard = enlargeCard.GetCardIndex(1);
        EnforcedCard.SetSize(1.5f);
        EnlargeCard.SetSize(1.5f);
        EnlargeCard.SetInteract(false);
        EnforcedCard.SetInteract(false);

#if DEMO_BUILD
        demoLogo.SetActive(true);
#else
        demoLogo.SetActive(false);
#endif

    }


    public UIBasic EnlargePanel;

    CardUI EnlargeCard;
    CardUI EnforcedCard;
    public ShowCards enlargeCard;

    public RelicsPanel EnlargeRelics;
    public EnemyTooltipPanel EnlargeEnemy;

    public GameObject PRIPanel;

    public GameObject PP;
    public GameObject RP;
    public GameObject EP;


    public GameObject DicSel;

    public UIBasic Statistics;
    

    public UIBasic CardPanel;
    public UIBasic RelicsPanel;
    public UIBasic EnemyPanel;

    public UIBasic DicSels;


    public UIBasic Menu;
    public UIBasic Title;

    public ShowCards cardPanel;

    public RelicViewController relicviewer;

    //public ShowRelics relicPanel;


    public ShowEnemy enemyPanel;

    public UIBasic Back;


    public GameObject demoLogo;



    public void GameOff()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif

    }

    public void GamePlay()
    {
        LO.enterM.GameStart();
    }

    Sequence sequence;



    public bool dicOn;

    public void DicButtonOff()
    {
        LoadOutManager.Instance.enterM.DelayCamPanel(2);
    }

    public void MenuActive(bool isUnlocked = false)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        LO.enterM.SetLockVillage();

        Menu.Close(0f);
        Title.Close(0f);

        sequence = DOTween.Sequence();
        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(0f, -20f, -10f), 3f));
        sequence.AppendInterval(3f);

        if (LO.progresser.GetUnlockLevel() < 4 && isUnlocked)
        {
            sequence.AppendCallback(() => OpenUnlockPopup(LO.progresser.GetUnlockLevel() - 1));
        }

        sequence.AppendCallback(() => LoadOutManager.Instance.enterM.EnterPanelShow());

        LO.enterM.Add();

        MenuClick?.Invoke();
    }

    public void MenuOn()
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        LO.enterM.SetLockVillage();

        sequence = DOTween.Sequence();
        sequence.AppendCallback(() => Menu.Close(-300f, 0f, 1f));
        sequence.AppendCallback(() => Title.Close(300f, 0f, 1f));
        sequence.AppendInterval(1f);
        sequence.AppendCallback(() => MenuCamera.Instance.ZoomIn(new Vector3(0f, -20f, -10f), 4f));
        sequence.AppendInterval(4f);

        sequence.AppendCallback(() => LoadOutManager.Instance.enterM.EnterPanelShow());


        MenuClick?.Invoke();
    }

    public void MenuDicButtonOn()
    {
        if (dicOn)
        {
            dicOn = false;
            DicSels.Close(0f, 0f, 0.7f);
        }
        else
        {
            dicOn = true;
            DicSelOn();
            //CheckOff();
        }
        MenuClick?.Invoke();
    }


    [SerializeField] Window unLockWindows;
    public void OpenUnlockPopup(int unlockLevel)
    {
        Window temp = unLockWindows;
        temp.SetWindowup();
        temp.SetText(LocalizationManager.GetLocalizedText($"LockOff-Header-{unlockLevel}"), 0);

#if DEMO_BUILD
        temp.SetText(LocalizationManager.GetLocalizedText($"LockOffDemo-Description-{unlockLevel}"), 1);
#else
        temp.SetText(LocalizationManager.GetLocalizedText($"LockOff-Description-{unlockLevel}"), 1);
#endif

        temp.SetObjOn(unlockLevel);
        temp.OpenScale(0f, 0f, 1f, 1f, 0.3f);
    }

    #region Dic

    private Property[] fullCardList;

    private Property[] ownedCardPool;
    private Relics[] ownedRelicPool;
    private EnemyProperty[] ownedEnemyPool;

    public void CacheOwnedCollections()
    {
        var progresser = LoadOutManager.Instance.progresser;

        ownedCardPool = LO.propertySO.GetProperties()
            .Where(p => progresser.GetOwnedCardIds().Contains(p.cardNumber))
            .ToArray();

        ownedRelicPool = LO.relicsList.relics
            .Where(r => progresser.GetOwnedRelicIds().Contains(r.relicNumber))
            .ToArray();

        ownedEnemyPool = LO.enemyProperties.GetPackableGroup()
            .Where(e => progresser.GetOwnedEnemyIds().Contains(e.EnemyNumber))
            .ToArray();
    }

    public void ShowOff()
    {
        CardPanel.Close(-300f, 0f, 0.3f);
        EnemyPanel.Close(-300f, 0f, 0.3f);
        RelicsPanel.Close(-300f, 0f, 0.3f);
    }

    public void DicSelOn()
    {
        DicSels.Open(0f, 0f, 0f);
    }

    public void FirstSet()
    {
        //CardOn(ownedCardPool);
        allCardToggle.onValueChanged.AddListener(DicAllCard);
        DicAllCard(allCardToggle.isOn);


        //relicPanel.SetUp(ownedRelicPool);

        relicviewer.Init(ownedRelicPool);
        //relicviewer.UpdateView();


        enemyPanel.Setup(ownedEnemyPool);
    }


    #region CardDic

    bool isCardSetted;

    public void DicShow()
    {
        CardPanel.Open(-300f, 0f, 0.3f);

    }

    private Property[] currentCardList;

    public void CardOn(Property[] cards)
    {
        //cardPanel.SetOff();
        currentCardList = cards;
        cardPanel.SetUp(cards, ClickType.Enlarge);
        cardPanel.SetSize(0.8f);
    }


    [SerializeField] private Toggle allCardToggle;

    bool isAllCardView = false; // 보기 모드 상태
    int? selectedElementIndex = null; // 현재 속성 필터 상태 (null = 전체)
    

    void UpdateDisplay()
    {
        // 필터 기준
        var all = isAllCardView ? fullCardList : ownedCardPool;

        Property[] filtered;
        if (selectedElementIndex.HasValue)
        {
            ElementType type = (ElementType)selectedElementIndex.Value;
            filtered = all.Where(p => p.cardElemental == type).ToArray();
        }
        else
        {
            filtered = all;
        }

        if (isAllCardView)
        {
            var ownedFiltered = ownedCardPool.Where(p => !selectedElementIndex.HasValue || p.cardElemental == (ElementType)selectedElementIndex).ToArray();
#if UNITY_EDITOR
            cardPanel.SetUpTrueBlack(ownedFiltered, filtered, ClickType.Enlarge, ClickType.Enlarge);
#else
            cardPanel.SetUpTrueBlack(ownedFiltered, filtered, ClickType.Enlarge, ClickType.None);
#endif

        }
        else
        {
            cardPanel.SetUp(filtered, ClickType.Enlarge);
        }

        cardPanel.SetSize(0.8f);
    }


    public void DicAllCard(bool check)
    {
        isAllCardView = check;
        UpdateDisplay(); // 한 함수로 통합
    }

    public ToggleManage cardToggle;


    public void DivisionDicPanel(int input)
    {
        if (selectedElementIndex == input)
        {
            selectedElementIndex = null; // 필터 해제
            cardToggle.ClickToggle(-1);
        }
        else
        {
            selectedElementIndex = input;
            cardToggle.ClickToggle(input);
        }

        UpdateDisplay(); // 상태에 따라 자동 처리


    }

#endregion

    public void DicRelics()
    {

        RelicsPanel.Open(-300f, 0f, 0.3f);
    }

    public void RelicShow(List<Relics> relics)
    {
        relicviewer.Setup(relics);
    }

    public ToggleManage relicToggle;
    int relicDivisionIndex = -1;

    public List<Relics> RelicsDivision(Relics[] relics, int tier)
    {
        List<Relics> temp = relics.Where(p => p.Tier == tier).ToList();

        RelicShow(temp);

        return temp;
    }

    public void DivisionRelicsPanel(int input)
    {
        if (relicDivisionIndex == input)
        {
            relicDivisionIndex = -1;
            relicToggle.ClickToggle(relicDivisionIndex);
            relicviewer.Setup(ownedRelicPool);
        }
        else
        {
            relicDivisionIndex = input;
            relicToggle.ClickToggle(relicDivisionIndex - 1);

            var filtered = ownedRelicPool.Where(p => p.Tier == input).ToArray();
            relicviewer.Setup(filtered);
        }
    }



    public void DicEnemy()
    {
        EnemyPanel.Open(-300f, 0f, 0.3f);
    }

    public List<EnemyProperty> EnemyDivision(EnemyProperty[] enemyProperties, ElementType type)
    {
        List<EnemyProperty> temp = enemyProperties.Where(p => p.ElementType == type).ToList();

        enemyPanel.Setup(temp);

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
            enemyPanel.Setup(ownedEnemyPool);
        }
        else
        {
            enemyDivisionIndex = input;
            enemyToggle.ClickToggle(enemyDivisionIndex);

            ElementType selected = (ElementType)input;
            var filtered = ownedEnemyPool.Where(e => e.ElementType == selected).ToArray();
            enemyPanel.Setup(filtered);
        }

    }

   

#endregion




    public void SetOff()
    {
        CardPanel.Close(0.5f);
        RelicsPanel.Close(0.5f);
        EnemyPanel.Close(0.5f);
    }



    #region EL

    public void CardReinforceButton()
    {
        //CardReinforce.Instance.SynthesisCard(EnlargeCard.property);
        //EnlargeCard.SetUp(EnlargeCard.property);
        //ShowOn();
    }

    public void ELSetOn(Property property)
    {
        EnlargePanel.Open(0f, 0f, 0.5f);
        EnlargeCard.SetUp(property);

        Property temp = Instantiate(property);
        temp.Reinforce(1);
        EnforcedCard.SetUp(temp);

#if UNITY_EDITOR
        LoadOutManager.Instance.OwnCards.Add(property.GetProperty(1));
#endif
    }
    public void ELSetOn(Relics relics)
    {
        EnlargePanel.Open(0f, 0f, 0.3f);
        EnlargeRelics.SetUp(relics);

#if UNITY_EDITOR
        LoadOutManager.Instance.OwnRelics.Add(Instantiate(relics));
#endif
    }
    public void ELSetOn(BasicItem item)
    {
        EnlargePanel.Open(0f, 0f, 0.3f);
        //EnlargeItem.SetUp(item);
    }
    public void ELSetOn(EnemyProperty enemy)
    {
        EnlargePanel.Open(0f, 0f, 0.3f);
        AudioManager.Instance.Play(enemy.sound);
        EnlargeEnemy.SetUp(enemy);

#if UNITY_EDITOR
        LoadOutManager.Instance.OwnEnemy.Add(enemy.GetEnemy(true));
#endif
    }

    public void ELSetoff()
    {
        //ToolTipManager.Instance.HideEnlargeTooltip();
        EnlargePanel.Close(0f, 0f, 0.3f);
        EnlargeCard.gameObject.SetActive(false);
        EnforcedCard.gameObject.SetActive(false);
        EnlargeRelics.gameObject.SetActive(false);
        EnlargeEnemy.gameObject.SetActive(false);

    }
    #endregion


}

[System.Serializable]
public class ProgressUI
{
    [Header("전체 해금 단계 표시")]
    [SerializeField] private TextMeshProUGUI unlockStageText;

    [Header("카드 진척도")]
    //[SerializeField] private TMP_Text cardTitleText;
    [SerializeField] private Slider cardSlider;
    [SerializeField] private TextMeshProUGUI cardText;

    [Header("유물 진척도")]
    //[SerializeField] private TMP_Text relicTitleText;
    [SerializeField] private Slider relicSlider;
    [SerializeField] private TextMeshProUGUI relicText;

    [Header("용병 진척도")]
    //[SerializeField] private TMP_Text mercTitleText;
    [SerializeField] private Slider enemySlider;
    [SerializeField] private TextMeshProUGUI enemyText;

    private const int MAX_UNLOCK_LEVEL = 4;
    public void UpdateUnlockStageText()
    {
        int internalLevel = LoadOutManager.Instance.progresser.GetUnlockLevel();
        int displayLevel = internalLevel; // 0-based → 1-based

        unlockStageText.text = $"{displayLevel} / {MAX_UNLOCK_LEVEL}";
    }

    public void UpdateUI()
    {
        UpdateUnlockStageText();

        var progresser = LoadOutManager.Instance.progresser;

        int ownedCards = progresser.GetOwnedCardIds().Count;
        int totalCards = LoadOutManager.Instance.propertySO.GetProperties().Length;
        SetSlider(cardSlider, cardText, ownedCards, totalCards);

        int ownedRelics = progresser.GetOwnedRelicIds().Count;
        int totalRelics = LoadOutManager.Instance.relicsList.relics.Length;
        SetSlider(relicSlider, relicText, ownedRelics, totalRelics);

        int ownedEnemies = progresser.GetOwnedEnemyIds().Count;
        int totalEnemies = LoadOutManager.Instance.enemyProperties.GetPackableGroup().Length;
        SetSlider(enemySlider, enemyText, ownedEnemies, totalEnemies);
    }

    private void SetSlider(Slider slider, TMP_Text text, int current, int max)
    {
        slider.minValue = 0;
        slider.maxValue = max;
        slider.value = current;

        text.text = $"{current} / {max}";
    }

}

[System.Serializable]
public class RelicViewController
{
    [SerializeField] private ScrollRect scrollRect;

    [SerializeField] private ShowRelics detailPanel;
    [SerializeField] private ShowRelics iconPanel;

    [SerializeField] private GameObject detailPanelGO;
    [SerializeField] private GameObject iconPanelGO;

    [SerializeField] private Toggle viewModeToggle;

    private bool isDetailView = true;
    private Relics[] relicList;
    private List<Relics> black;

    public void InitOnly()
    {
        viewModeToggle.onValueChanged.AddListener(OnToggleChanged);

        ApplyViewMode(viewModeToggle.isOn); // 초기값 반영
    }
    public void Init(Relics[] relics, List<Relics> blackList = null)
    {
        relicList = relics;

        Setup(relics, blackList);

        viewModeToggle.onValueChanged.AddListener(OnToggleChanged);

        ApplyViewMode(viewModeToggle.isOn); // 초기값 반영
    }

    public void Setup(Relics[] relics, List<Relics> blackList = null)
    {
        relicList = relics;
        this.black = blackList;

        detailPanel.SetUp(relicList, black);
        iconPanel.SetUp(relicList, black);
    }
    public void Setup(List<Relics> relics, List<Relics> blackList = null)
    {
        relicList = relics?.ToArray();
        this.black = blackList;

        detailPanel.SetUp(relicList, black);
        iconPanel.SetUp(relicList, black);
    }

    private void OnToggleChanged(bool isOn)
    {
        ApplyViewMode(isOn);
    }

    private void ApplyViewMode(bool showDetail)
    {
        isDetailView = showDetail;

        detailPanelGO.SetActive(isDetailView);
        iconPanelGO.SetActive(!isDetailView);

        scrollRect.content = showDetail
            ? detailPanelGO.GetComponent<RectTransform>()
            : iconPanelGO.GetComponent<RectTransform>();

        if (black != null)
        {
            UpdateView();
        }
    }

    public void UpdateView()
    {
        if (relicList == null) return;

        if (isDetailView)
            detailPanel.SetUp(relicList, black);
        else
            iconPanel.SetUp(relicList, black);
    }
}