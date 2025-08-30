using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "SetDangerLevel", menuName = "AbActive/System/SetDangerLevel")]
public class SetDangerLevel : AbActive
{

    public bool isMinus;

    public override void Activate(int num)
    {
        if (isMinus)
        {
            StageManager.Instance.plutoSystem.CountPlus(-num);
        }
        else
        {
            StageManager.Instance.plutoSystem.CountPlus(num);
        }
    }

}