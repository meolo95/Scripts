using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "AbandonAllAllies", menuName = "Events/AbandonAllAllies")]
public class AbandonAllAllies : BasicEvent
{

    public override bool Activate()
    {
        PlayerManager.Instance.AbandonAll();
        return true;
    }


    public override bool If()
    {
        if (PlayerManager.Instance.fStructures.Count >= 1)
        {
            return true;
        }
        return false;
    }
}
