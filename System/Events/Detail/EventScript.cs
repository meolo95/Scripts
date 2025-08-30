using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[System.Serializable]
[CreateAssetMenu(fileName = "EventScript", menuName = "Events/EventScript")]
public class EventScript : ScriptableObject
{

    public string code;

    public bool[] phase = new bool[4]
    {
        true, true, true, true
    };

    public bool disposable = true;

    public string Name => $"Event-{code}-Name";
    //public string Name;

    public Sprite Sprite;
    public bool imageChange;

    public bool isUsingImage;

    public string Description => $"Event-{code}-Description";

    public int EventNumber;


    //public int buttonNumber;
    //public int addNumber;

    //public string[] ButtonDescription;

    public Sprite[] ButtonSprite;

    //public string[] AddDescription;

    public Pair<BasicEvent, int>[] Condition;

    public Pair<BasicEvent, int>[] OpeningEvent;
    

    public Pair<BasicEvent, int>[] Events1;
    public Pair<BasicEvent, int>[] Events2;
    public Pair<BasicEvent, int>[] Events3;
    public Pair<BasicEvent, int>[] Events4;


    public EventScript[] NextEvents;
    public EventScript[] FalseEvents;


#if UNITY_EDITOR
    private void OnValidate()
    {
        //Set();
    }

    public void Set()
    {// 1. code ← asset 파일 이름
        string path = AssetDatabase.GetAssetPath(this);
        string filename = System.IO.Path.GetFileNameWithoutExtension(path);
        if (!string.IsNullOrEmpty(filename) && code != filename)
        {
            code = filename;
            EditorUtility.SetDirty(this);
        }
    }
#endif






    public string GetAddDescriptionKey(int index)
    {
        return $"Event-{code}-AddDescription-{index}";
    }

    public string GetButtonDescriptionKey(int index)
    {
        return $"Event-{code}-ButtonDescription-{index}";
    }
}
