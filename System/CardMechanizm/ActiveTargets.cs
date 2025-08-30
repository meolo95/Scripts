using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "ActiveTargets", menuName = "AbActive/ActiveTargets")]
public class ActiveTargets : ScriptableObject
{
    public Pair<int, int>[] xy;


}
