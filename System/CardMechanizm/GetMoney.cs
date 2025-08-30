using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetMoney", menuName = "AbActive/Money/GetMoney")]
public class GetMoney : AbActive
{

    public bool isMinus;

    public override int InterNumber(int input, Structure caster)
    {
        return input;
    }
    public override void Activate(int num, Structure caster)
    {
        EffectActive(caster, caster);

        if (isMinus)
        {
            StageManager.Instance.Moneys.MoneySet(InterNumber(-num, caster));
        }
        else
        {
            StageManager.Instance.Moneys.MoneySet(InterNumber(num, caster));
        }
    }
}
