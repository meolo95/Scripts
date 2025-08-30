using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "SaveEvent", menuName = "Events/SaveEvent")]
public class SaveEvent : BasicEvent
{
    public bool isStash;

    public override bool Activate()
    {
        if (isStash)
        {
            StageManager.Instance.StashOpen();
        }
        else
        {
            EventManager.Instance.specific.IsAfterMap = false;
            StageManager.Instance.EscapeTheTarkov();
        }
        return true;
    }
}
