using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleAnimation : MonoBehaviour
{
    public float time;
    public string sound;
    public void OnEnable()
    {
        StartCoroutine(DeActivate());
        AudioManager.Instance.Play(sound);
    }

    IEnumerator DeActivate()
    {
        yield return new WaitForSeconds(time);
        gameObject.SetActive(false);
    }
}
