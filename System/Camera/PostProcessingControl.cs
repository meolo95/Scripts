using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Rendering.Universal;
using DG.Tweening;

[System.Serializable]
public class PostProcessingControl : MonoBehaviour
{
    public Volume volume;
    private ColorAdjustments colorGrading;
    private void Awake()
    {
        if (volume.profile.TryGet(out colorGrading))
        {

        }
    }

    Sequence sequence;

    public void ColorAdjust(float input, float time)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }

        sequence = DOTween.Sequence();

        sequence.Append(
            DOTween.To(() => colorGrading.saturation.value, x => colorGrading.saturation.value = x, input, time)
        );


    }
}
