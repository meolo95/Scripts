using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingPanel : MonoBehaviour
{
    public UIBasic settingBar;
    public UIBasic gameBar;
    public UIBasic audioBar;

    public void OnSetting()
    {
        settingBar.Close(0f);
        gameBar.Close(0f);
        audioBar.Close(0f);

        settingBar.Open(0f, -300f, 0.5f);
        gameBar.Open(300f, 0f, 0.5f);
        audioBar.Open(-300f, 0f, 0.5f);
    }
}
