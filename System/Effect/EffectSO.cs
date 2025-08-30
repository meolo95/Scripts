using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class EffectSO : ScriptableObject
{
    public float time;
    public float EffectTime;
    public float coolTime;

    public new string name;
    public virtual float Time
    {
        get;
    }

    public float shakeTime = 0.2f;
    public float magnitude = 0.2f;

    public float delay;


    public float scale = 1f;


    public virtual void Excute(Structure target, Structure caster, Buff buff)
    {

    }
    public virtual void Excute(Structure target, Structure caster)
    {

    }
    public virtual void Excute(LineCell target)
    {

    }
    public virtual void Excute(Structure caster)
    {

    }

    public virtual void Excute(Structure caster, bool IsMinus)
    {
    }

    public virtual void Excute(Structure caster, Structure target, Vector3 pos)
    {

    }

    public virtual void Excute(Vector3 pos)
    {

    }

    public virtual void Excute(Vector3 pos, bool IsMinus)
    {

    }

    public virtual void Shake()
    {
        CameraZoomIn.Instance.Shake(shakeTime, magnitude, delay);
        
    }

    public IEnumerator Delay(float time)
    {
        yield return new WaitForSeconds(time);
        CameraZoomIn.Instance.Shake(shakeTime, magnitude);
    }
    
}
