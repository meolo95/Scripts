using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "DemageCellsElementByMana", menuName = "AbActive/Element/DemageCellsElementByMana")]
public class DemageCellsElementByMana : DemageCellsElement
{

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        if (isTrueDamage)
        {
            return input * PlayerManager.Instance.pStructure.Mana;
        }
        return caster.casterCalculation(elementType, input,isReversed) * PlayerManager.Instance.pStructure.Mana;
    }

    public override int InterNumber(int input, Structure caster)
    {
        if (isTrueDamage)
        {
            return input * PlayerManager.Instance.pStructure.Mana;
        }
        return caster.casterCalculation(elementType, input) * PlayerManager.Instance.pStructure.Mana;
    }
}
