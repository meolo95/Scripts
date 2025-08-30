using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "ShakeEvent", menuName = "Events/ShakeEvent")]
public class ShakeEvent : BasicEvent
{

    public float shakeTime;
    public float magnitude;
    public float delay;

    public float time;
    public float alpha;

    public override bool Activate()
    {
        //CameraZoomIn.Instance.Shake(shakeTime, magnitude);
        //CameraZoomIn.Instance.SetScreen(time, alpha);

        EventManager.Instance.effect.Shake(shakeTime, magnitude, delay);

        //AudioManager.Instance.Play("EventShake");
        return true;
    }
}
