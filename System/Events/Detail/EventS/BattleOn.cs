using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "BattleOn", menuName = "Events/BattleOn")]
public class BattleOn : BasicEvent
{
    [Header("Addressables")]
    public string enemyGroupAddress;
    public bool isBoss;

    private EnemyGroup _cachedGroup;
    public EnemyGroup EnemyGroup => _cachedGroup ??= AddressableManager.Instance.GetCached<EnemyGroup>(enemyGroupAddress);

    public bool isRandom;


    public override bool Activate(int input)
    {

        if (isRandom)
        {
            EventManager.Instance.specific.IsAfterBattle = true;
            StageManager.Instance.EnemyStage(false);
            return true;
        }
        EventManager.Instance.specific.IsAfterBattle = true;
        StageManager.Instance.EnemyStage(EnemyGroup.enemyGrids, true, isBoss);

        return true;
    }
}