using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


[CreateAssetMenu (fileName = "BuffList", menuName = "Scriptable Object/BuffList")]
public class BuffList : ScriptableObject
{

    public Buffs[] buffs;

    public void OnValidate()
    {
#if UNITY_EDITOR

        for (int i = 0; i < buffs.Length; i++)
        {
            buffs[i].BuffKey = i;
            EditorUtility.SetDirty(buffs[i]);
        }


#endif
    }
}


