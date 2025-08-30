using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemEscape : ItemInfo
{
    [SerializeField] Resource resource;
    bool Check;

    public override void SetUp(BasicItem item)
    {
        base.SetUp(item);
        Check = false;
    }

    public void OnClick()
    {
        if (Check)
        {
            //resource.UnPack(item);
            Check = false;
        }
        else
        {
        }
    }

    public void OnClickEnlarge()
    {
        MenuUIManager.Instance.ELSetOn(item);
    }
}
