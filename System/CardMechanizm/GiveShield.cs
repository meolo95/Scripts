using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GiveShield", menuName = "AbActive/GiveShield")]
public class GiveShield : Shield
{

    public override int ReturnNumber(int input, Structure target, Structure caster)
    {
        return target.ShieldCalculation(input);
    }
    public override void Activate(int num, LineCell target, Structure caster)
    {
        EffectActive(target.GetStructure(), caster);

        ShieldEffect(target.GetStructure(), caster);


        ShieldApply(target, num, caster);
    }


}


public class Shield : AbActive
{
    public EffectSO shieldEffect;

    public void ShieldEffect(Structure target, Structure caster)
    {
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => shieldEffect.Excute(target, target), shieldEffect.Time);
    }


}
