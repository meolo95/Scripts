using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;

public class RelicsEscape : RelicsInfo
{
    [SerializeField] Sprite empty;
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

    public override void SetBlack(List<Relics> BalckList)
    {
        if (BalckList.Contains(relics))
        {
            Check = true;
        }
    }

    public ButtonDeco deco;

    public override void SetUp(Relics relic)
    {
        base.SetUp(relic);
        Check = false;
    }

    public override void Click()
    {
        if (relics != null)
        {
            Check = clickHandler.HandleClick(relics);
        }
    }

    private void Update()
    {
        //render.SetColor(Check);
    }

    public void OnClick()
    {
        if (Check)
        {
            if (LoadOutManager.Instance.enterM.UnPack(relics))
            {
                Check = false;
            }
        }
        else
        {
            if (LoadOutManager.Instance.enterM.Pack(relics, this))
            {
                Check = true;
            }
        }
    }

    public override void DeActivate()
    {
        base.DeActivate();
        //RelicsManager.Instance.OnStackChanged -= UIupdate;

        //RelicsManager.Instance.UnUse(relics);

        relics = null;
        //isUsing = false;
        image.sprite = empty;
        Check = false;
        
    }
    public void OnClickEnlarge()
    {
        Debug.Log($"[OnClickEnlarge] called on object: {gameObject.name}, relics: {relics}");
        if (relics == null)
        {
            Debug.Log("OnLargeRelicsNull");
        }
        MenuUIManager.Instance.ELSetOn(relics);
    }
}
