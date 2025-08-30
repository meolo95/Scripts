using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfTutorial", menuName = "AbActive/If/IfTutorial")]
public class IfTutorial : AbActive
{
    public override bool If(int input)
    {
        return LoadOutManager.Instance.progresser.IsFirstPlay();
    }
}