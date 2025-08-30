using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Locker
{
    public GameObject Lock;
    public bool isLocked = false;
    public void SetLock(bool check)
    {
        isLocked = check;
        Lock.SetActive(check);
    }
}
