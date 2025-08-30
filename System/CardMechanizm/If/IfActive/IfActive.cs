using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfActive", menuName = "AbActive/If/IfActive")]
public class IfActive : AbActive
{
    public AbActive IfAb;
    public AbActive TrueActive;
    public AbActive FalseActive;

    public int AddNum;


    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return TrueActive.InterNumberPreview(input, caster, isReversed);
    }

    public override int InterNumber(int input, Structure caster)
    {
        return TrueActive.InterNumber(input, caster);
    }


    public override void Activate(int num, LineCell cell, Structure caster)
    {
        if(IfAb.If(cell))
        {
            TrueActive.Activate(num, cell, caster);
        }
        else
        {
            FalseActive.Activate(AddNum, cell, caster);
        }
    }

    public override bool Predict(int num, LineCell target, Structure caster)
    {
        if (IfAb.If(target))
        {
            return TrueActive.Predict(num, target, caster);
        }
        else
        {
            return FalseActive.Predict(num, target, caster);
        }
    }

    public override List<LineCell> Targets(LineCell cell, ActiveTargets actT, Structure caster)
    {
        if (IfAb.If(cell))
        {
            return TrueActive.Targets(cell, TrueActive.activeTargets, caster);
        }
        else
        {
            return FalseActive.Targets(cell, FalseActive.activeTargets, caster);
        }
    }
}
