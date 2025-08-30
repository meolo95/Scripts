using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PresetNode : Node
{
    [Header("Addressables")]
    public string enemyGroupAddress;
    public string eventAddress;

    private EnemyGroup _cachedGroup;
    public EnemyGroup presetEnemy => _cachedGroup ??= AddressableManager.Instance.GetCached<EnemyGroup>(enemyGroupAddress);



    private EventScript _cachedEvent;
    public EventScript presetEvent => _cachedEvent ??= AddressableManager.Instance.GetCached<EventScript>(eventAddress);

    public string[] flagNames;

    public void SetTutorialFlag()
    {
        foreach (var flag in flagNames)
        {
            TutorialManager.Instance.SetFlag(flag);
        }
    }
}
