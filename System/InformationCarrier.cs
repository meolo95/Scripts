using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InformationCarrier : MonoBehaviour
{
    public static InformationCarrier Instance;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //public KeywordList keywordList;

    public KeywordDictionary keywordList;

    public Sprite[] ElementIcons;
}
