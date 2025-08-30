using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetMaxHPEvent", menuName = "Events/GetMaxHPEventt")]
public class GetMaxHPEvent : BasicEvent
{


    public override bool Activate(int input)
    {

        return true;
    }
}
