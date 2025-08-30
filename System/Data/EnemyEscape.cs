using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyEscape : EnemyInfo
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
            deco?.SetSelected(check);
        }
    }

    public override void SetBlack(List<EnemyProperty> BlackList)
    {
        if (BlackList.Contains(enemy))
        {
            Check = true;
        }
    }

    public ButtonDeco deco;

    public GameObject eliteIcon;
    public GameObject eliteFrame;
    public GameObject basicFrame;

    public override void SetUp(EnemyProperty enemy)
    {
        base.SetUp(enemy);
        Check = false;
        SetFrame();
    }

    public void SetFrame()
    {
        if (enemy.IsElite)
        {
            if (eliteIcon != null) eliteIcon.SetActive(true);
            if (eliteFrame != null) eliteFrame.SetActive(true);
            if (basicFrame != null) basicFrame.SetActive(false);
        }
        else
        {
            if (eliteIcon != null) eliteIcon.SetActive(false);
            if (eliteFrame != null) eliteFrame.SetActive(false);
            if (basicFrame != null) basicFrame.SetActive(true);
        }
    }

    private void Update()
    {
        //render.SetColor(Check);
    }

    public override void SetOff()
    {
        Check = false;
        if (volume != null)
        {
            volume.text = "";
        }
        gameObject.SetActive(false);
    }

    public override void SetOffOnly()
    {
        front.gameObject.SetActive(false);
        parts.gameObject.SetActive(false);
        image.gameObject.SetActive(false);
        backGround.gameObject.SetActive(false);

        enemy = null;
        Check = false;
        if (volume != null)
        {
            volume.text = "";
        }

        isUsing = false;
    }

    public override void Click()
    {
        Check = clickHandler.HandleClick(enemy);
    }

    public void OnClick()
    {
        if (Check)
        {
            LoadOutManager.Instance.enterM.UnPack(enemy);
            //resource.UnPack(enemy);
            Check = false;
        }
        else
        {
            if (LoadOutManager.Instance.enterM.Pack(enemy, this))
            {
                Check = true;
            }
        }
    }

    public void OnClickEnlarge()
    {
        MenuUIManager.Instance.ELSetOn(enemy);
    }


    
}
