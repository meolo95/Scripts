using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VillageControl : MonoBehaviour
{
    public GameObject[] upButtons;

    public Building[] building;

    public GameObject[] downButtons;

    public void SetLockVillage(Progresser progresser)
    {
        int level = progresser.GetUnlockLevel();
        if (level > 3)
        {
            level = 3;
        }
        

        for (int i = 0; i < upButtons.Length; i++)
        {
            upButtons[i].SetActive(false);
            downButtons[i].SetActive(false);
            building[i].SetUnLock(false);
        }

        for (int i = 0; i < level; i++)
        {
            upButtons[i].SetActive(true);
            downButtons[i].SetActive(true);
            building[i].SetUnLock(true);
        }


    }
}


[System.Serializable]
public class Building
{
    public string keyUnlock;
    public string keyLocked;

    public void SetUnLock(bool check)
    {
        var unlock = SceneUIManager.Instance.GetUI(keyUnlock);
        var locked = SceneUIManager.Instance.GetUI(keyLocked);

        if (unlock != null) unlock.SetActive(check);
        if (locked != null) locked.SetActive(!check);
    }
}