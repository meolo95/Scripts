using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Progresser
{


    private int maxUnlockLevel = 4;

    private PlayerHistoryData history;
    private PlayerProgressData progress;

    public void Load()
    {
        
        progress = DataManager.Instance.LoadProgressData();
        history = DataManager.Instance.LoadHistoryData();

    }

    public void Save()
    {
        DataManager.Instance.SaveProgressData(progress);
        DataManager.Instance.SaveHistoryData(history);
    }


    public int GetUnlockLevel()
    {
#if DEMO_BUILD
        return Mathf.Min(progress.UnlockLevel, 3);
#else
        return progress.UnlockLevel;
#endif
    }

    public void SetUnlockLevel(int level)
    {
        progress.UnlockLevel = Mathf.Clamp(level, 0, maxUnlockLevel);
        Save();
    }

    public bool IncreaseUnlockLevel()
    {
        if (progress.UnlockLevel < maxUnlockLevel)
        {
#if DEMO_BUILD

            if (progress.UnlockLevel < 3)
            {
                progress.UnlockLevel++;
                Save();
                return true;
            }
            else
            {
                Save();
                return false;
            }

#else
            progress.UnlockLevel++;
            Save();
            return true;
#endif
        }
        return false;
    }

    // 튜토리얼 메서드
    public int GetTutorialFloor() => progress.TutorialFloor;

    public void SetTutorialFloor(int floor)
    {
        progress.TutorialFloor = floor;
        Save();
    }

    public bool IsFirstPlay() => progress.FirstPlay;

    public void MarkFirstPlayDone()
    {
        progress.FirstPlay = false;
        Save();
    }


    // 기록 관련 메서드들

    public void RegisterDefaultFromKeyList(KeyListSO keyList, System.Action<int> registerAction)
    {
        if (keyList == null || keyList.keys == null) return;

        foreach (int key in keyList.keys)
        {
            registerAction?.Invoke(key);
        }
    }


    public void RegisterOwnedCard(int cardId)
    {
        if (!history.ownedCardIds.Contains(cardId))
        {
            history.ownedCardIds.Add(cardId);
            DataManager.Instance.SaveHistoryData(history);
        }
    }

    public void RegisterOwnedRelic(int relicId)
    {
        if (!history.ownedRelicIds.Contains(relicId))
        {
            history.ownedRelicIds.Add(relicId);
            DataManager.Instance.SaveHistoryData(history);
        }
    }

    public void RegisterOwnedEnemy(int enemyId)
    {
        if (!history.ownedEnemyIds.Contains(enemyId))
        {
            history.ownedEnemyIds.Add(enemyId);
            DataManager.Instance.SaveHistoryData(history);
        }
    }

    public void GetAllRegister()
    {

    }

    // 조회용
    public IReadOnlyList<int> GetOwnedCardIds() => history.ownedCardIds;
    public IReadOnlyList<int> GetOwnedRelicIds() => history.ownedRelicIds;
    public IReadOnlyList<int> GetOwnedEnemyIds() => history.ownedEnemyIds;
}
