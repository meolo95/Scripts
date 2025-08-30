using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu (fileName = "ActiveList")]
public class ActiveList : ScriptableObject
{
    public AbActive[] actives;

    public ActiveTargets Default;

    public void OnValidate()
    {
        foreach (var active in actives)
        {
            if (active.activeTargets == null)
            {
                active.activeTargets = Default;
            }

        }



    }
}
