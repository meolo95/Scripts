using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileParabolaAll : ProjectileParabola
{
    public bool isToEnemy;
    public Vector3 targetPos;
    public void SetUp(string name, float time, Vector3 target, Structure caster, EffectSO Impact, bool isToEnemy)
    {
        this.name = name;
        this.time = time;
        this.Impact = Impact;
        this.targetPos = target;
        this.isToEnemy = isToEnemy;
        this.caster = caster;
    }
}
