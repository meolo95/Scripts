using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "SetBankInterest", menuName = "AbActive/Money/SetBankInterest")]
public class SetBankInterest : AbActive
{

    public bool IsAdd;

    public override int InterNumber(int input)
    {
        return input;
    }
    public override void Activate(int num)
    {
        if (!IsAdd)
        {
            StageManager.Instance.Moneys.SetMaxInterest(num);
        }
        else
        {
            StageManager.Instance.Moneys.AddMaxInterest(num);
        }
        
    }
}
