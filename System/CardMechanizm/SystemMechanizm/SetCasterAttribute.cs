using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "SetCasterAttribute", menuName = "AbActive/SetCasterAttribute")]
public class SetCasterAttribute : AbActive
{

    public override void Activate(int num, Structure caster)
    {
        caster.SetElement(elementType, true);
    }
}
