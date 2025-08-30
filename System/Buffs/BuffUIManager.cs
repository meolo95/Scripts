using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

[System.Serializable]
public class BuffUIManager
{
    public BuffUI[] buffUIs;

    public Stack<BuffUI> EmptyUIs = new Stack<BuffUI>();

    public Dictionary<Buff, BuffUI> UsingUIs = new Dictionary<Buff, BuffUI>();

    public void AwakeSetUp()
    {
        foreach (var ui in buffUIs)
        {
            EmptyUIs.Push(ui);
        }
    }

    public void ResetUI()
    {
        for (int i = UsingUIs.Count - 1; i >= 0; i--)
        {
            var ui = UsingUIs.ElementAt(i);
            ui.Value.UISetUp(0);
            EmptyUIs.Push(ui.Value);
            UsingUIs.Remove(ui.Key);
        }
    }

    public void GetBuff(Buff buff)
    {
        var ui = EmptyUIs.Pop();
        ui.SetUp(buff);
        UsingUIs.Add(buff, ui);
    }


    public void HighlightBuff(Buff buff)
    {
        if (UsingUIs.ContainsKey(buff))
        {
            UsingUIs[buff].Highlight();
            AudioManager.Instance.Play("Buff");
            //UsingUIs[buff].Highlight();
            //AudioManager.Instance.Play("Buff");
        }
    }

    public void SetAlphaBuff(bool check)
    {
        foreach (var ui in UsingUIs)
        {
            ui.Value.SetAlpha(check);
        }
    }

    public void Set(Buff buff, int input)
    {
        //UsingUIs[buff].SetUp(input);
    }

    public void UISet(Buff buff, int input)
    {
        if (UsingUIs.ContainsKey(buff))
        {
            if (input != 0)
            {
                UsingUIs[buff].UISetUp(input);
            }
            else
            {
                UsingUIs[buff].UISetUp(input);
                DeleteBuff(buff);
            }
        }
        else
        {
            if (input != 0)
            {
                GetBuff(buff);
                UsingUIs[buff].UISetUp(input);
            }
        }
    }

    public void DeleteBuff(Buff buff)
    {
        var ui = UsingUIs[buff];
        UsingUIs.Remove(buff);
        EmptyUIs.Push(ui);
        
    }
}
