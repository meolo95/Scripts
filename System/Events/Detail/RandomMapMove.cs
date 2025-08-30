using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "RandomMapMove", menuName = "Events/RandomMapMove")]
public class RandomMapMove : BasicEvent
{
    public override bool Activate()
    {

        
        StageManager.Instance.MoveToNode(null);

        return true;
    }
}
