using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectDirection : BasicEffect
{
    [SerializeField] GameObject[] SubParticles;

    [SerializeField] Vector3 MRot;
    [SerializeField] Vector3 PRot;

    public override void SetUp(string name, float time)
    {
        this.name = name;
        this.time = time;
    }

    public void AddSetUp(bool IsMinus)
    {
        if (IsMinus)
        {
            foreach (var particle in SubParticles)
            {
                particle.transform.localRotation = Quaternion.Euler(MRot);
            }
        }
        else
        {
            foreach (var particle in SubParticles)
            {
                particle.transform.localRotation = Quaternion.Euler(PRot);
            }
        }
    }
}
