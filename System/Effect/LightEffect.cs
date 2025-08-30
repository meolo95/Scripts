using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightEffect : MonoBehaviour
{
    //[SerializeField] Light2D Glight; // Light2D 컴포넌트
    [SerializeField] float time;
    [SerializeField] float delay;

    private void OnEnable()
    {
        //Glight.intensity = 1.0f;
        // Light2D의 intensity를 트위닝하여 0.3으로 변경
        //DOTween.To(() => Glight.intensity, x => Glight.intensity = x, 0.1f, 0.5f);
        //StartCoroutine(FadeOut());

        if (StageManager.Instance != null)
        {
            if (StageManager.Instance.lighter != null)
            {
                StageManager.Instance.lighter.Global(0.1f, time, delay);
            }
        }
    }



}
