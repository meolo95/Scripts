using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "KeywordList", menuName = "Scriptable Object/KeywordList")]
public class KeywordList : ScriptableObject
{

    public TooltipContent[] keywords;

    public KeywordCard[] cards;

    private void OnValidate()
    {

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
#endif
    }
}
