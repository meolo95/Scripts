using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectTrs : BasicEffect
{
    public GameObject targetEffect;
    //public Vector3 position;
    //public Vector3 rotation;
    //public Vector3 scale;

    //public bool randRotation;

    public override void SetUp(string name, float time)
    {
        this.name = name;
        this.time = time;

        float rot = Utils.GetRandomFloat(0f, 360f);

        targetEffect.transform.rotation = Quaternion.Euler(0f, 0f, rot);
    }


}
