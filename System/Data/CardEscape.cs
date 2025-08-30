using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class CardEscape
{
    bool check;

    public bool Check
    {
        get
        {
            return check;
        }
        set
        {
            check = value;
            deco.SetSelected(check);
        }
    }

    public ButtonDeco deco;


    


    public bool OnClick(Property property)
    {
        if (Check)
        {
            LoadOutManager.Instance.enterM.UnPack(property);
            //button.ColorChange(false);
            //render.OutLined(false);
            Check = false;
            return false;
        }
        else
        {
            if (LoadOutManager.Instance.enterM.Pack(property, this))
            {
                //button.ColorChange(true);
                Check = true;
                return true;
                //render.OutLined(true);
            }
        }
        return false;
    }


    

}


[System.Serializable]
public class CardLarge
{
    public void OnClickEnlarge(Property property)
    {
        MenuUIManager.Instance.ELSetOn(property);
    }
}
