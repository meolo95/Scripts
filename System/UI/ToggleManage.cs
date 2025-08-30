using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ToggleManage : MonoBehaviour
{
    public ButtonDeco[] decos;
    public int selectedIndex = -1;





    public void ClickToggle(int input)
    {
        if (input == -1)
        {
            for (int i = 0; i < decos.Length; i++)
            {
                decos[i].isSelected = false;
            }
        }
        else
        {
            for (int i = 0; i < decos.Length; i++)
            {
                decos[i].isSelected = (i == input); // 선택된 버튼만 true
            }
        }
    }

    public int GetSelectedIndex()
    {
        return selectedIndex;
    }

}
