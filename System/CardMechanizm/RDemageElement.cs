using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "RDemageElement", menuName = "AbActive/Element/RDemageElement")]
public class RDemageElement : ElementAttack
{
    public int addInput;

    


    

    
    public override bool Predict(int num, LineCell target, Structure caster)
    {
        foreach (LineCell cell in Targets(target, activeTargets, caster))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUISetUp(num, ReturnNumber(num, cell.GetStructure(), caster), ReturnNumber(ForceNumber(100, caster), cell.GetStructure(), caster), elementType);
            }
        }
        return true;
    }
}
