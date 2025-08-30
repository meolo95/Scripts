using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using DG.Tweening;
using System.Reflection;

public class BoardLightManager : MonoBehaviour
{

    public Light2D GlobalLight;
    public Light2D[] Middles;
    public Light2D MMiddle;

    public Light2D[] OtherLight;

    public float globalDefault;
    public float middleDefault;

    Sequence sequence;

    public void Global(float intensity, float duration, float delay = 0f)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }

        sequence = DOTween.Sequence();

        sequence.AppendInterval(delay);

        sequence.Append(DOTween.To(() => GlobalLight.intensity, x => GlobalLight.intensity = x, 0f, 0.04f));

        foreach (var light in Middles)
        {
            sequence.Join(DOTween.To(() => light.intensity, x => light.intensity = x, 0.15f, 1f));
        }
        //sequence.Join(DOTween.To(() => MMiddle.intensity, x => MMiddle.intensity = x, 0.05f, 1f));

        foreach (var light in OtherLight)
        {
            //sequence.Join(DOTween.To(() => light.intensity, x => light.intensity = x, intensity, 0.2f));
        }

        sequence.AppendInterval(duration - 1f);

        sequence.Append(DOTween.To(() => GlobalLight.intensity, x => GlobalLight.intensity = x, globalDefault, 1f));

        foreach (var light in Middles)
        {
            sequence.Join(DOTween.To(() => light.intensity, x => light.intensity = x, middleDefault, 1f));
        }
        //sequence.Join(DOTween.To(() => MMiddle.intensity, x => MMiddle.intensity = x, 0.3f, 1f));


        foreach (var light in OtherLight)
        {
            //sequence.Join(DOTween.To(() => light.intensity, x => light.intensity = x, 1.2f, 0.5f));
        }
    }


}
