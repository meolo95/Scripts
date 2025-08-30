using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TogglePanel
{
    public UIBasic TogglePage;

    public UIBasic[] panels;
    public UIGlow[] buttons;

    int panelIndex = 0;

    public void On()
    {
        TogglePage.Open(-300f, 0f, 0.7f);
        buttons[panelIndex].SetTextOnOff(true);
    }
    public void Off()
    {
        TogglePage.Close(-300f, 0f, 0.7f);
    }


    public void OpenPanel(float x, float y, float time, int input)
    {
        if (panelIndex == input)
        {

        }
        else
        {
            panels[input].Open(x, y, time);
            panels[panelIndex].Close(x, y, time);

            buttons[input].SetTextOnOff(true);
            buttons[panelIndex].SetTextOnOff(false);

            panelIndex = input;

            
        }
    }

    public void ClosePanel(float x, float y, float time)
    {
        panels[panelIndex].Close(x, y, time);
        buttons[panelIndex].SetTextOnOff(false);
    }
}
