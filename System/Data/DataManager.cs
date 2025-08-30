using System.Collections;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;
using System.IO;
using System.Linq;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    private string cardDataFilePath;
    private string relicDataFilePath;
    private string itemDataFilePath;
    private string enemyDataFilePath;

    private string historyDataFilePath;
    private string progressDataFilePath;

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

        // 각 데이터 타입별 파일 경로 설정
        cardDataFilePath = Path.Combine(Application.persistentDataPath, "cardData.json");
        relicDataFilePath = Path.Combine(Application.persistentDataPath, "relicData.json");
        enemyDataFilePath = Path.Combine(Application.persistentDataPath, "enemyData.json");

        historyDataFilePath = Path.Combine(Application.persistentDataPath, "historyData.json");
        progressDataFilePath = Path.Combine(Application.persistentDataPath, "progressData.json");
    }

    public void SaveCardData(CardData cardData)
    {
        string json = JsonUtility.ToJson(cardData);
        string encryptedJson = EncryptionUtility.Encrypt(json);
        File.WriteAllText(cardDataFilePath, encryptedJson);
    }

    public CardData LoadCardData()
    {
        if (File.Exists(cardDataFilePath))
        {
            string encryptedJson = File.ReadAllText(cardDataFilePath);
            string json = EncryptionUtility.Decrypt(encryptedJson);
            return JsonUtility.FromJson<CardData>(json);
        }

        return new CardData();
    }

    public void SaveRelicData(RelicData relicData)
    {
        string json = JsonUtility.ToJson(relicData);
        string encryptedJson = EncryptionUtility.Encrypt(json);
        File.WriteAllText(relicDataFilePath, encryptedJson);
    }

    public RelicData LoadRelicData()
    {
        if (File.Exists(relicDataFilePath))
        {
            string encryptedJson = File.ReadAllText(relicDataFilePath);
            string json = EncryptionUtility.Decrypt(encryptedJson);
            return JsonUtility.FromJson<RelicData>(json);
        }

        return new RelicData();
    }

    public void SaveItemData(ItemData itemData)
    {
        string json = JsonUtility.ToJson(itemData);
        string encryptedJson = EncryptionUtility.Encrypt(json);
        File.WriteAllText(itemDataFilePath, encryptedJson);
    }

    public ItemData LoadItemData()
    {
        if (File.Exists(itemDataFilePath))
        {
            string encryptedJson = File.ReadAllText(itemDataFilePath);
            string json = EncryptionUtility.Decrypt(encryptedJson);
            return JsonUtility.FromJson<ItemData>(json);
        }

        return new ItemData();
    }

    public void SaveEnemyData(EnemyData enemyData)
    {
        string json = JsonUtility.ToJson(enemyData);
        string encryptedJson = EncryptionUtility.Encrypt(json);
        File.WriteAllText(enemyDataFilePath, encryptedJson);
    }

    public EnemyData LoadEnemyData()
    {
        if (!File.Exists(enemyDataFilePath))
            return new EnemyData();

        string encryptedJson = File.ReadAllText(enemyDataFilePath);
        string json = EncryptionUtility.Decrypt(encryptedJson);

        //  신버전 구조라면 그대로 로드
        if (json.Contains("\"enemyId\""))
        {
            return JsonUtility.FromJson<EnemyData>(json);
        }

        //  구버전 구조라면 변환
        LegacyEnemyData legacy = JsonUtility.FromJson<LegacyEnemyData>(json);
        EnemyData migrated = new EnemyData
        {
            enemies = legacy.enemies.Select(id => new EnemyEntry
            {
                enemyId = id,
                isElite = false // 기본값 부여
            }).ToArray()
        };

        return migrated;
    }

    public void SaveHistoryData(PlayerHistoryData historyData)
    {
        string json = JsonUtility.ToJson(historyData);
        string encryptedJson = EncryptionUtility.Encrypt(json);
        File.WriteAllText(historyDataFilePath, encryptedJson);
    }

    public PlayerHistoryData LoadHistoryData()
    {
        if (File.Exists(historyDataFilePath))
        {
            string encryptedJson = File.ReadAllText(historyDataFilePath);
            string json = EncryptionUtility.Decrypt(encryptedJson);
            return JsonUtility.FromJson<PlayerHistoryData>(json);
        }

        return new PlayerHistoryData();
    }



    private PlayerHistoryData cachedHistory;

    public void RegisterOwnedCard(int cardId)
    {
        if (cachedHistory == null)
            cachedHistory = LoadHistoryData();

        if (!cachedHistory.ownedCardIds.Contains(cardId))
        {
            cachedHistory.ownedCardIds.Add(cardId);
            SaveHistoryData(cachedHistory);
        }
    }

    public void RegisterOwnedRelic(int relicId)
    {
        if (cachedHistory == null)
            cachedHistory = LoadHistoryData();

        if (!cachedHistory.ownedRelicIds.Contains(relicId))
        {
            cachedHistory.ownedRelicIds.Add(relicId);
            SaveHistoryData(cachedHistory);
        }
    }

    public void RegisterOwnedEnemy(int enemyId)
    {
        if (cachedHistory == null)
            cachedHistory = LoadHistoryData();

        if (!cachedHistory.ownedEnemyIds.Contains(enemyId))
        {
            cachedHistory.ownedEnemyIds.Add(enemyId);
            SaveHistoryData(cachedHistory);
        }
    }

    public void SaveProgressData(PlayerProgressData data)
    {
#if UNITY_EDITOR
        //return;
#endif

        string json = JsonUtility.ToJson(data);
        string encryptedJson = EncryptionUtility.Encrypt(json);
        File.WriteAllText(progressDataFilePath, encryptedJson);
    }

    public PlayerProgressData LoadProgressData()
    {

#if UNITY_EDITOR
        //return new PlayerProgressData();
#endif

        if (File.Exists(progressDataFilePath))
        {
            string encryptedJson = File.ReadAllText(progressDataFilePath);
            string json = EncryptionUtility.Decrypt(encryptedJson);
            return JsonUtility.FromJson<PlayerProgressData>(json);
        }

        return new PlayerProgressData();
    }


}