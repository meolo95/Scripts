using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.UI;

public class LoadOutManager : MonoBehaviour
{
    public static LoadOutManager Instance;

    public Progresser progresser = new Progresser();
    [SerializeField] private KeyListSO defaultCardKeyList;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        Application.targetFrameRate = 60; // FPS 제한
        QualitySettings.vSyncCount = 0; // VSync 끄기 
        Application.runInBackground = true;
    }

    public EnterManager enterM;

    

    private void Start()
    {
        Load();
        SaveSystem.Instance.LoadGame();
        progresser.RegisterDefaultFromKeyList(defaultCardKeyList, progresser.RegisterOwnedCard);

        enterM.Setup();

    }


    private void Update()
    {
    }

    public TarcovSelector tarcovSelector = new TarcovSelector();

    private PropertySO _propertySO;
    public PropertySO propertySO => _propertySO ??= AddressableManager.Instance.GetCached<PropertySO>("PropertySO");


    private RelicsList _relicsList;
    public RelicsList relicsList => _relicsList ??= AddressableManager.Instance.GetCached<RelicsList>("RelicList");


    public ItemList itemList;

    private EnemyProperties _enemyProperties;
    public EnemyProperties enemyProperties => _enemyProperties ??= AddressableManager.Instance.GetCached<EnemyProperties>("EnemyProperties");

    

    public List<Property> OwnCards = new List<Property>();
    public List<Relics> OwnRelics = new List<Relics>();
    public List<BasicItem> OwnItems = new List<BasicItem>();
    public List<EnemyProperty> OwnEnemy = new List<EnemyProperty>();

    public void HowManyNumberOfRelic()
    {
        int count = 0;

        foreach (var relic in relicsList.relics)
        {
            if (relic.unLock != 4)
            {
                if (!relic.isEvent)
                {
                    count++;
                }
            }
        }

        Debug.Log(count);
    }


    public void Save(List<Property> cards, List<Relics>relics, List<BasicItem>items, List<EnemyProperty>enemies)
    {
        foreach (var card in cards)
        {
            OwnCards.Add(card.GetProperty());
            progresser.RegisterOwnedCard(card.cardNumber);
        }
        foreach (var relic in relics)
        {
            OwnRelics.Add(Instantiate(relic));
            progresser.RegisterOwnedRelic(relic.relicNumber);
        }
        foreach (var enemy in enemies)
        {
            OwnEnemy.Add(enemy.GetEnemy());
            progresser.RegisterOwnedEnemy(enemy.EnemyNumber);
        }


        OutSave();
    }

    public void RegisterForEditer()
    {
        

        foreach (var enemy in enemyProperties.enemyProperty)
        {
            if (enemy.isCatchable)
            {
                progresser.RegisterOwnedEnemy(enemy.EnemyNumber);
            }
        }
    }
    
    public void OutSave()
    {
        Debug.Log("Persistent Data Path: " + Application.persistentDataPath);
        tarcovSelector.SaveCard(OwnCards);
        tarcovSelector.SaveRelic(OwnRelics);
        tarcovSelector.SaveEnemy(OwnEnemy);
    }

    public void Load()
    {
        progresser.Load();


        CardData loadedCardData = DataManager.Instance.LoadCardData();
        RelicData loadedRelicData = DataManager.Instance.LoadRelicData();
        //ItemData loadedItemData = DataManager.Instance.LoadItemData();
        EnemyData loadedEnemyData = DataManager.Instance.LoadEnemyData();

        LoadOwnCards(loadedCardData);
        LoadOwnRelics(loadedRelicData);
        //LoadOwnItems(loadedItemData);
        LoadOwnEnemies(loadedEnemyData);
    }

    

    private void LoadOwnCards(CardData loadedCardData)
    {
        OwnCards.Clear();

        if (loadedCardData?.pairs == null)
        {
            Debug.LogWarning("CardData.pairs is null. 초기화된 데이터일 수 있음.");
            return;
        }

        foreach (Pair<int, int> cardInfo in loadedCardData.pairs)
        {
            Property property = propertySO.GetPropertyByCardNumber(cardInfo.Key);
            if (property != null)
            {
                Property clonedProperty = property.GetProperty();
                clonedProperty.enforce = cardInfo.Value;
                OwnCards.Add(clonedProperty);

                progresser.RegisterOwnedCard(cardInfo.Key);
            }
        }
    }

    private void LoadOwnRelics(RelicData loadedRelicData)
    {
        OwnRelics.Clear();

        if (loadedRelicData?.relics == null)
        {
            Debug.LogWarning("CardData.pairs is null. 초기화된 데이터일 수 있음.");
            return;
        }

        foreach (int relicId in loadedRelicData.relics)
        {
            Relics relic = relicsList.GetRelicById(relicId);
            if (relic != null)
            {
                Relics clonedRelic = Instantiate(relic);
                OwnRelics.Add(clonedRelic);

                progresser.RegisterOwnedRelic(relicId);
            }
        }
    }

    private void LoadOwnItems(ItemData loadedItemData)
    {
        OwnItems.Clear();
        foreach (int itemId in loadedItemData.items)
        {
            BasicItem item = itemList.GetItemById(itemId);
            if (item != null)
            {
                OwnItems.Add(item);
            }
        }
    }

    private void LoadOwnEnemies(EnemyData loadedEnemyData)
    {
        OwnEnemy.Clear();

        if (loadedEnemyData?.enemies == null)
        {
            Debug.LogWarning("CardData.pairs is null. 초기화된 데이터일 수 있음.");
            return;
        }

        foreach (var entry in loadedEnemyData.enemies)
        {
            EnemyProperty enemyTemplate = enemyProperties.GetEnemyByNumber(entry.enemyId, entry.isElite);
            if (enemyTemplate != null)
            {
                EnemyProperty clonedEnemy = enemyTemplate.GetEnemy();
                OwnEnemy.Add(clonedEnemy);

                progresser.RegisterOwnedEnemy(entry.enemyId);
            }
        }
    }




}
