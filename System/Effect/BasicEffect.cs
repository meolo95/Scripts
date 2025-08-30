using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEffect : MonoBehaviour
{
    public new string name;
    public float time;

    public virtual void SetUp(string name, float time)
    {
        this.name = name;
        this.time = time;
    }

    public virtual void OnEnable()
    {
        StartCoroutine(Push(time));
    }

    public virtual IEnumerator Push(float time)
    {
        if (time == -1)
        {
            yield return null;
        }
        else
        {
            yield return new WaitForSeconds(time);
            VFXObjectPool.Instance.Push(gameObject, name);
        }
    }
}
