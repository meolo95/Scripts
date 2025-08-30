using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetAllies", menuName = "Events/GetAllies")]
public class GetAllies : BasicEvent
{

    public EnemyProperty allies;

    public bool isRandom;
    public bool isNonText;


    public override bool If()
    {
        if (PlayerManager.Instance.IsEmptySpace())
        {
            return true;
        }
        return false;
    }

    public override bool Activate(int input)
    {

        Vector3 startPos = CameraOrt.Instance.ResolutionConverter(Utils.RandomPos(new Vector3(920f, 0f, 0f), 300f, 0f));


        ActionQueueManager.Instance.EnqueueEmpty(0.1f);
        //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => UIEffectManager.Instance.VFXPull("UITrail02", startPos, Utils.RectToWorld(iconRect), 1f), 1f);
        //ActionQueueManager.Instance.EnqueueVoidAction(() => UIEffectManager.Instance.VFXPull("UISparkle", Utils.RectToWorld(iconRect), 3f));

        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => UIEffectManager.Instance.VFXPull("UITrail02", startPos, PlayerManager.Instance.iconRect.position, 1f), 1f);
        ActionQueueManager.Instance.EnqueueVoidAction(() => UIEffectManager.Instance.VFXPull("UISparkle", PlayerManager.Instance.iconRect.position, 3f));



        StageManager.Instance.AddOrigin(allies);


        return true;
    }

    public override string Setup(int input)
    {

        return "+" + allies.Name + "+";
    }

    public override EnemyProperty ReturnEnemy()
    {
        if (!isNonText)
        {
            return allies;
        }
        return null;
    }
}
