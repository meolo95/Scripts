using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfRelics", menuName = "AbActive/If/IfRelics")]
public class IfRelics : AbActive
{

    public override bool If(int number)
    {
        if (RelicsManager.Instance.relicInven.holdingRelics.Count >= number)
        {
            return true;
        }
        return false;
    }


}
