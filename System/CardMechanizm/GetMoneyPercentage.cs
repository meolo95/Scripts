using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetMoneyPercentage", menuName = "AbActive/Money/GetMoneyPercentage")]
public class GetMoneyPercentage : AbActive
{
    public override int InterNumber(int input, Structure caster)
    {
        return input;
    }
    public override void Activate(int num, Structure caster)
    {
        EffectActive(caster, caster);
        StageManager.Instance.Moneys.MoneySet((int)(StageManager.Instance.Moneys.Money * num / 100));
    }
}
