using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class Window : UIBasic
{

    [SerializeField] GameObject[] objs;

    [SerializeField] TextMeshProUGUI[] texts;


    public void SetOff()
    {
        CloseScale(0f, 0f, 0.3f);
    }

    public void SetWindowup()
    {
        foreach (var text in texts)
        {
            text.gameObject.SetActive(false);
        }

        foreach (var obj in objs)
        {
            obj.gameObject.SetActive(false);
        }
    }

    public void SetText(string text, int sequence)
    {


        if (texts.Length <= sequence)
        {
            return;
        }

        TextMeshProUGUI temp = texts[sequence];

        temp.gameObject.SetActive(true);

        temp.text = text;
    }

    public void SetObjOn(int sequence)
    {
        if (objs.Length <= sequence)
        {
            return;
        }

        objs[sequence].gameObject.SetActive(true);
    }
}
