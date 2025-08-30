using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "SetInterest", menuName = "AbActive/Money/SetInterest")]
public class SetInterest : AbActive
{

    public bool IsAdd;

    public override int InterNumber(int input, Structure caster)
    {
        return input;
    }
    public override void Activate(int num, Structure caster)
    {
        if (!IsAdd)
        {
            StageManager.Instance.Moneys.SetInterest(num);
        }
        else
        {
            StageManager.Instance.Moneys.AddInterest(num);
        }
        
    }
}
