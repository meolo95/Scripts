using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfMana", menuName = "AbActive/If/IfMana")]
public class IfMana : AbActive
{
    public override bool If(int input)
    {
        if (PlayerManager.Instance.pStructure.Mana >= input)
        {
            return true;
        }
        return false;
    }

    public override bool Predict(int num, LineCell target, Structure caster)
    {
        return If(num);
    }

}
