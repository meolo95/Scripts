using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GateWayMove", menuName = "Events/GateWayMove")]
public class GateWayMove : BasicEvent
{
    public override bool Activate()
    {

        
        StageManager.Instance.MoveToGateWay();

        return true;
    }
}
