using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "SetMaxLevel", menuName = "AbActive/System/SetMaxLevel")]
public class SetMaxLevel : AbActive
{


    public override void Activate(int num)
    {

        StageManager.Instance.selector.SetMaxLevel(num);
    }

}