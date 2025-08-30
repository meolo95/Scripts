using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GiveBuffByCells", menuName = "AbActive/GiveBuffByCells")]
public class GiveBuffByCells : GiveBuff
{
    public EffectType eType;


    public override void Activate(int num, LineCell target, Structure caster)
    {


        if (eType == EffectType.AllAtOnce)
        {
            EffectActive(target.GetStructure(), caster);
        }
        CellsActivate(eType, num, buff, BuffApply, caster, target);
    }

}
