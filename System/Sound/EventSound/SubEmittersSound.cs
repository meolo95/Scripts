using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubEmittersSound : MonoBehaviour
{
    public string soundName;
    public float delay = 0;

    public void OnEnable()
    {
        StartCoroutine(Play());
    }

    IEnumerator Play()
    {
        yield return new WaitForSeconds(delay);
        AudioManager.Instance.Play(soundName);
    }

}
