using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "CleavingBuffByHand", menuName = "AbActive/Cleaving/CleavingBuffByHand")]
public class CleavingBuffByHand : CleavingBuff
{

    public override int InterNumber(int input)
    {
        return CardManager.Instance.Hand.Count * input;
    }
    


}
