using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfStage", menuName = "AbActive/If/IfStage")]
public class IfStage : AbActive
{
    public bool Equal;
    
    public override bool If(int number)
    {
        if (StageManager.Instance.floorSystem.FloorNumber == number)
        {
            return true;
        }
        else
        {
            return false;
        }

    }

    public override bool Predict(int num, LineCell target)
    {
        return If(target);
    }

}
