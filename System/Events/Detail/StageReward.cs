using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "StageReward", menuName = "Events/StageReward")]
public class StageReward : BasicEvent
{
    [SerializeField] BasicEvent[] actives;

    public override bool Activate()
    {
        if (!StageManager.Instance.IsTutorial())
        {
            actives[StageManager.Instance.floorSystem.FloorNumber].Activate(0);
        }
        return true;
    }
}
