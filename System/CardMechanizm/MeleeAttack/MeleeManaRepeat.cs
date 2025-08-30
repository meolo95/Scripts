using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[CreateAssetMenu (fileName = "MeleeManaRepeat", menuName = "AbActive/Melee/MeleeManaRepeat")]
public class MeleeManaRepeat : Melees
{
    public Melees meleeActive;
    public int length;
    public override int InterNumber(int input, Structure caster)
    {
        return meleeActive.InterNumber(input, caster);
    }
    public override int ReturnNumber(int num, Structure target, Structure caster)
    {
        return meleeActive.ReturnNumber(num, target, caster);
    }

    public override void Activate(int num, Structure caster)
    {
        for (int i = 0; i < PlayerManager.Instance.pStructure.Mana; i++)
        {
            meleeActive.Activate(num, caster);
        }

    }

    public override bool Predict(int num, Structure caster)
    {
        return meleeActive.Predict(num, caster);
    }
    
    public override List<LineCell> Targets(Structure caster)
    {
        return meleeActive.Targets(caster);
    }
}
