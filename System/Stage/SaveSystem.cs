using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Linq;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }
    private string runDataFilePath;
    private RunData currentRun;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 파일 경로 설정
            runDataFilePath = Path.Combine(Application.persistentDataPath, "runData.json");

        }
        else
        {
            Destroy(gameObject);
        }
    }

    public RunData SavedData()
    {
        return currentRun;
    }
    public bool IsSaved()
    {
        if (currentRun == null)
        {
            return false;
        }
        return currentRun.isSaved;
    }

    /// <summary>
    /// 현재 게임 상태를 저장
    /// </summary>
    public void SaveGame()
    {
        if (StageManager.Instance.IsTutorial())
        {
            return;
        }

        currentRun = BuildRunData();
        string json = JsonUtility.ToJson(currentRun, true);
        string encrypted = EncryptionUtility.Encrypt(json);
        File.WriteAllText(runDataFilePath, encrypted);
        Debug.Log("[SaveSystem] Game saved to " + runDataFilePath);
    }

    /// <summary>
    /// 저장된 상태가 있으면 불러오기
    /// </summary>
    public void LoadGame()
    {
        if (File.Exists(runDataFilePath))
        {
            string encrypted = File.ReadAllText(runDataFilePath);
            string json = EncryptionUtility.Decrypt(encrypted);
            currentRun = JsonUtility.FromJson<RunData>(json);
            //ApplyRunData(currentRun);
            Debug.Log("[SaveSystem] Game loaded from " + runDataFilePath);
        }
        else
        {
            Debug.Log("[SaveSystem] No save file found at " + runDataFilePath);
        }
    }

    /// <summary>
    /// 저장된 런 데이터를 완전히 삭제합니다.
    /// </summary>
    public void DeleteSave()
    {
        if (File.Exists(runDataFilePath))
        {
            File.Delete(runDataFilePath);
            Debug.Log("[SaveSystem] Save file deleted.");
        }
        else
        {
            Debug.Log("[SaveSystem] No save file to delete.");
        }

        currentRun = null; // 메모리 상에서도 초기화
    }


    /// <summary>
    /// RunData 빌드 (각 매니저에서 데이터 추출 구현 필요)
    /// </summary>
    private RunData BuildRunData()
    {
        var data = new RunData();

        data.isSaved = true;

        data.mapNodes = SerializeMapNodes();
        data.playerData = PlayerData();
        data.cards = CardData();
        data.relics = RelicData();
        data.mercenaries = AllyData();
        data.stageSaveData = StageData();
        data.encounteredEvents = EncounterEvents();
        data.removedRelicPool = RemovedRelicPool();
        data.usedEnemyGroups = UsedEnemy();

        data.runRecorder = StageManager.Instance.recorder;

        data.activeInfoData = ActiveData();

        // TODO: MapManager, PlayerManager 등에서 실제 데이터 수집
        // 예:
        // data.currentFloor = MapManager.Instance.CurrentFloor;
        // data.playerData.hp = PlayerManager.Instance.CurrentHP;

        return data;
    }

    private List<NodeSaveData> SerializeMapNodes()
    {
        var map = StageManager.Instance.CurrentMap();
        var list = new List<NodeSaveData>();

        foreach (var node in map.Nodes)
        {

            var nd = new NodeSaveData
            {
                number = node.number,
                nodeType = node.Ntype,
                x = node.InverseCorrection().x,
                y = node.InverseCorrection().y,
                connectedNodeIds = node.nodes
                    .Select(n => n.number)
                    .ToList()
            };

            list.Add(nd);
        }

        return list;
    }

    private PlayerSaveData PlayerData()
    {
        var playerData = new PlayerSaveData();
        playerData.maxHp = PlayerManager.Instance.pStructure.MaxHp;
        playerData.hp = PlayerManager.Instance.pStructure.Hp;

        playerData.coordinate = BatchManager.Instance.GetCoordinate(PlayerManager.Instance.pStructure);

        return playerData;
    }

    private List<CardSaveData> CardData()
    {
        var cards = new List<CardSaveData>();
        var tempCard = StageManager.Instance.OriginBase();

        foreach (var card in tempCard)
        {
            var cd = new CardSaveData
            {
                id = card.cardNumber,
                enforce = card.enforce
            };


            cards.Add(cd);
        }

        return cards;
    }

    public List<RelicSaveData> RelicData()
    {
        var relics = new List<RelicSaveData>();
        var tempRelics = RelicsManager.Instance.relicInven.holdingRelics;

        foreach (var relic in tempRelics)
        {
            var rc = new RelicSaveData();
            rc.id = relic.relicNumber;
            rc.equipped = RelicsManager.Instance.IsEquiped(relic);
            rc.stack = relic.stack;

            relics.Add(rc);
        }

        return relics;

    }

    public List<EnemySaveData> AllyData()
    {
        var allies = new List<EnemySaveData>();
        var tempAllies = PlayerManager.Instance.fStructures;

        foreach (var ally in tempAllies)
        {
            var al = new EnemySaveData();
            al.id = ally.property.EnemyNumber;
            al.maxHP = ally.MaxHp;
            al.currentHP = ally.Hp;

            if(ally.IsEquipped())
            {
                al.isEquipped = true;
                al.equippedRelicNumber = ally.relicPieceInven.equippedRelic.relicNumber;
            }
            else
            {
                al.isEquipped = false;
                al.equippedRelicNumber = 0;
            }

            if (ally.enemyType == EnemyType.Elite)
            {
                al.isElite = true;
            }
            else
            {
                al.isElite = false;
            }

            al.coordinate = BatchManager.Instance.GetCoordinate(ally);

            allies.Add(al);
        }
        return allies;

    }

    public StageSaveData StageData()
    {
        var stages = new StageSaveData();

        MoneyManu money = StageManager.Instance.Moneys;
        stages.gold = money.Money;


        stages.basicIncome = money.BasicIncome;
        stages.plutoCount = StageManager.Instance.plutoSystem.PlutoCount;
        stages.floor = StageManager.Instance.floorSystem.FloorNumber;
        stages.floorType = StageManager.Instance.floorType;
        stages.currentNodeID = StageManager.Instance.CurrentMap().CurrentNode.number;
        stages.level = StageManager.Instance.selector.Level;
        stages.moneyRate = StageManager.Instance.Moneys.moneyRate;
        stages.maxInterest = StageManager.Instance.Moneys.maxInterest;
        stages.difficulty = StageManager.Instance.Difficulty;

        stages.DuplicatedRelicKeys = RelicsManager.Instance.DuplicationActiveKeys;
        stages.addRelicMax = RelicsManager.Instance.AddMax;
        stages.playerIndex = PlayerManager.Instance.currentPlayer.skillIndex;
        
        stages.maxLevel = StageManager.Instance.selector.maxLevel;

        StageManager.Instance.selector.Saver(ref stages.rerollLimit, ref stages.rerollMoney, ref stages.deletePrice, ref stages.basicLevelMoney);

        return stages;
    }

    public List<int> EncounterEvents()
    {
        List<int> events = new List<int>();

        foreach (var code in StageManager.Instance.eventor.UsedEvents)
        {
            events.Add(code.EventNumber);
        }

        return events;
    }

    public List<int> RemovedRelicPool()
    {
        List<int> relics = new List<int>();

        foreach (var code in RelicsManager.Instance.relicsPot)
        {
            relics.Add(code.relicNumber);
        }

        return relics;
    }

    public List<int> UsedEnemy()
    {
        List<int> enemies = new List<int>();

        foreach (var code in StageManager.Instance.enemySelector.RemovedGroup)
        {
            enemies.Add(code);
        }

        return enemies;
    }

    public ActiveInfoData ActiveData()
    {
        var activeInfo = new ActiveInfoData();
        activeInfo.heroSkillKillCount = StageManager.Instance.activeInformation.heroSkillKillCount;
        activeInfo.activeKillCount0 = StageManager.Instance.activeInformation.activeStack;
        activeInfo.activeStack1 = StageManager.Instance.activeInformation.activeShieldStack;
        activeInfo.activeStack2 = StageManager.Instance.activeInformation.activeKillStack;

        return activeInfo;
    }

}





[System.Serializable]
public class RunData
{
    public bool isSaved;

    public List<NodeSaveData> mapNodes;                   // 맵 노드들 상태
    public PlayerSaveData playerData;                     // 플레이어 상태 (체력, 골드, 버프 등)
    public List<CardSaveData> cards;                      // 카드 목록
    public List<RelicSaveData> relics;                    // 유물 목록
    public List<EnemySaveData> mercenaries;               // 고용한 용병들
    public List<int> encounteredEvents;                   // 이미 발생한 이벤트 ID들
    public List<int> removedRelicPool;                    // 얻지 못하도록 제거된 유물 ID
    public List<int> usedEnemyGroups;                     // 이미 등장한 적 그룹 패턴 ID
    public Recorder runRecorder;                          // 통계 정보

    public StageSaveData stageSaveData;

    public ActiveInfoData activeInfoData;
}

[System.Serializable]
public class NodeSaveData
{
    public int number;                   // 노드 고유 번호
    public NodeType nodeType;
    public float x;
    public float y;
    public List<int> connectedNodeIds;   // int 리스트로 변경
}

[System.Serializable]
public class PlayerSaveData
{
    public int hp;
    public int maxHp;

    public Pair<int, int> coordinate;
}

[System.Serializable]
public class StageSaveData
{
    public int difficulty;

    public int level;
    public int maxLevel = 9;

    public int gold;
    public int bank;
    public int basicIncome;

    public float moneyRate;
    public int maxInterest;
    //public float bankRate;

    public int plutoCount;
    public int floor;
    public int floorType;

    public int currentNodeID;

    public List<int> DuplicatedRelicKeys;
    public int addRelicMax;

    public int playerIndex;


    public int rerollLimit;
    public int deletePrice;
    public int rerollMoney;
    public int basicLevelMoney;
}

[System.Serializable]
public class CardSaveData
{
    public int id;
    public int enforce;
}

[System.Serializable]
public class RelicSaveData
{
    public int id;
    public bool equipped;
    public int stack;
}

[System.Serializable]
public class EnemySaveData
{
    public int id;
    public int currentHP;
    public int maxHP;

    public bool isEquipped;
    public int equippedRelicNumber;

    public bool isElite;

    public Pair<int, int> coordinate;
}

[System.Serializable]
public class ActiveInfoData
{
    public int heroSkillKillCount;
    public int activeKillCount0;
    public int activeStack1;
    public int activeStack2;
}