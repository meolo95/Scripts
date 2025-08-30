using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "UpStair", menuName = "Events/UpStair")]
public class UpStair : BasicEvent
{
    public override bool Activate()
    {
        IngameUIManager.Instance.FrontBFade(true, 0.5f);
        IngameUIManager.Instance.MapClose();
        StageManager.Instance.StairStage();
        EventManager.Instance.specific.IsAfterMap = false;
        return true;
    }
}
