using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Recorder
{
    public int killCount = 0;
    public int movedNodes = 0;
    public int visitedNeutralEvents = 0;
    public int visitedEnemies = 0;
    public int visitedElites = 0;
    public int combatCount = 0;
    public int maxReachedFloor = 0;
    public int finalGold = 0;
    public int collectedRelics = 0;
    public int collectedCards = 0;
    public float playTime = 0f;

    public void SetRecord(Recorder newRecord)
    {
        killCount = newRecord.killCount;
        movedNodes = newRecord.movedNodes;
        visitedElites = newRecord.visitedElites;
        visitedNeutralEvents = newRecord.visitedNeutralEvents;
        visitedEnemies = newRecord.visitedEnemies;
        combatCount = newRecord.combatCount;
        maxReachedFloor = newRecord.maxReachedFloor;
        finalGold = newRecord.finalGold;
        collectedCards = newRecord.collectedCards;
        collectedRelics = newRecord.collectedRelics;
        playTime = newRecord.playTime;
    }

    public void Reset()
    {
        killCount = 0;
        movedNodes = 0;
        visitedNeutralEvents = 0;
        visitedEnemies = 0;
        visitedElites = 0;
        combatCount = 0;
        maxReachedFloor = 0;
        finalGold = 0;
        collectedRelics = 0;
        playTime = 0f;
        collectedCards = 0;
    }


    public bool IsUnlockable()
    {
        if (maxReachedFloor > 0)
        {
            return true;
        }

        if (finalGold > 300)
        {
            return true;
        }

        if (visitedEnemies > 6)
        {
            return true;
        }

        if (visitedElites > 3)
        {
            return true;
        }

        if (combatCount > 8)
        {
            return true;
        }

        if (visitedNeutralEvents > 6)
        {
            return true;
        }

        if (playTime > 300f)
        {
            return true;
        }


        return false;
    }

}
