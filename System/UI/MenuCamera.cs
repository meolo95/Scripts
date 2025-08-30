using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MenuCamera : MonoBehaviour
{
    public static MenuCamera Instance;

    public PostProcessingControl control;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    private Sequence currentSequence;

    public void ZoomIn(Vector3 targetPosition, float moveDuration)
    {


        // 현재 실행 중인 시퀀스가 있다면 취소
        if (currentSequence != null)
        {
            if (currentSequence.IsPlaying())
            {
                currentSequence.Kill();
            }
        }

        currentSequence = DOTween.Sequence();


        currentSequence.Append(transform.DOMove(new Vector3(targetPosition.x, targetPosition.y, targetPosition.z), moveDuration).SetEase(Ease.InOutQuad));




        //currentSequence.Join(DOTween.To(() => Camera.main.orthographicSize, x => Camera.main.orthographicSize = x, zoomInSize, zoomDuration));


    }

    public void ColorGrading(float input, float time)
    {
        control.ColorAdjust(input, time);
    }

}
