using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "SetNegoFree", menuName = "AbActive/System/SetNegoFree")]
public class SetNegoFree : AbActive
{
    public override void Activate(int num)
    {

        Negotiation.Instance.SetNextNegoFree();
    }

}