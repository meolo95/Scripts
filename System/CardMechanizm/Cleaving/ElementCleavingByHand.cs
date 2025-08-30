using Demo_Project;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


[System.Serializable]
[CreateAssetMenu(fileName = "ElementCleavingByHand", menuName = "AbActive/Cleaving/ElementCleavingByHand")]
public class ElementCleavingByHand : ElementCleaving
{

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        if (isTrueDamage)
        {
            return CardManager.Instance.Hand.Count * input;
        }

        return caster.casterCalculation(elementType, CardManager.Instance.Hand.Count * input, isReversed);
    }

    public override int InterNumber(int input, Structure caster)
    {
        if (isTrueDamage)
        {
            return CardManager.Instance.Hand.Count * input;
        }

        return caster.casterCalculation(elementType, CardManager.Instance.Hand.Count * input);
    }

}