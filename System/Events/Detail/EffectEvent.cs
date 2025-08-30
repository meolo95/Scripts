using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "EffectEvent", menuName = "Events/EffectEvent")]
public class EffectEvent : BasicEvent
{
    public string name;
    public Vector3 pos;
    public float time = 5f;

    public override bool Activate()
    {
        UIEffectManager.Instance.VFXPull(name, pos, time);
        return true;
    }
}
