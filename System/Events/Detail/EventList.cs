using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "EventList", menuName = "Events/EventList")]
public class EventList : ScriptableObject
{
    public EventScript[] Events;


    public EventScript GetRandomEvents()
    {
        return Events[Utils.GetRandomIndex(0, Events.Length)];
    }

    public EventScript GetName(string name)
    {
        foreach (var evt in Events)
        {
            if (evt != null && evt.name == name)
                return evt;
        }

        Debug.LogWarning($"Event with name '{name}' not found.");
        return null;
    }

}
