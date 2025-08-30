using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class CameraZoomIn : MonoBehaviour
{
    public static CameraZoomIn Instance;

    public float zoomSpeed = 1.0f;
    public float minZoom = 3.0f;
    public float maxZoom = 50.0f;

    public float panSpeed = 20f;  // 카메라 이동 속도
    public float panBorderThickness = 10f;  // 가장자리 감지 두께

    Vector3 origin;

    public Vector2 panLimitX; // x축 이동 범위 (최소값, 최대값)
    public Vector2 panLimitY; // y축 이동 범위 (최소값, 최대값)

    bool IsZoonIn;

    public ScreenEffect screenEffect;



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
        origin = new Vector3(0f, 0f, -10f);
    }



    private Sequence currentSequence;
    private Sequence anotherSequence;

    bool IsZoomed;

    public void ZoomIn(Vector3 targetPosition, float zoomInSize, float moveDuration, float zoomDuration, Action callback, bool ZoomCheck)
    {


        // 현재 실행 중인 시퀀스가 있다면 취소
        if (currentSequence != null)
        {
            if (currentSequence.IsPlaying())
            {
                currentSequence.Kill();
            }
        }
        if (anotherSequence != null)
        {
            if (anotherSequence.IsPlaying())
            {
                anotherSequence.Kill();
            }
        }

        IsZoomed = ZoomCheck;

        currentSequence = DOTween.Sequence();


        currentSequence.Append(transform.DOMove(new Vector3(targetPosition.x, targetPosition.y, transform.position.z), moveDuration));




        currentSequence.Join(DOTween.To(() => Camera.main.orthographicSize, x => Camera.main.orthographicSize = x, zoomInSize, zoomDuration));
        currentSequence.OnComplete(() => callback?.Invoke());


    }


    public void SetScreen(float time, float input)
    {
        screenEffect.SetAlpha(input, time);
    }


    void CameraMoving()
    {
        StartCoroutine(Wait());
        IEnumerator Wait()
        {
            yield return new WaitForSeconds(1f);
            Camera.main.transform.DOMove(new Vector3(0f, 0f, -10f), 0f);
        }
        //Camera.main.transform.DOMove(new Vector3(0f, 0f, -10f), 0.2f);
    }

    public void Shake(float duration, float magnitude, float delay = 0f)
    {
        if (currentSequence != null)
        {
            if (currentSequence.IsPlaying())
            {
            }
            else
            {

                if (anotherSequence != null)
                {
                    if (anotherSequence.IsPlaying())
                    {
                        if (!IsZoomed)
                        {
                            anotherSequence.Kill();
                            Camera.main.transform.DOMove(new Vector3(0f, 0f, -10f), 0f);
                        }
                    }
                }

                anotherSequence = DOTween.Sequence();
                int vibrato = Mathf.CeilToInt(duration * 100);
                anotherSequence.AppendInterval(delay);
                anotherSequence.Append(transform.DOShakePosition(duration, new Vector3(magnitude, magnitude, 0), vibrato, 90, false, true)).SetUpdate(false);
                
            }
        }
        else
        {
            if (anotherSequence != null)
            {
                if (anotherSequence.IsPlaying())
                {
                    if (!IsZoomed)
                    {
                        anotherSequence.Kill();
                        Camera.main.transform.DOMove(new Vector3(0f, 0f, -10f), 0f);
                    }
                }
            }
            anotherSequence = DOTween.Sequence();
            int vibrato = Mathf.CeilToInt(duration * 100);
            anotherSequence.AppendInterval(delay);
            anotherSequence.Append(transform.DOShakePosition(duration, new Vector3(magnitude, magnitude, 0), vibrato, 90, false, true)).SetUpdate(false);
        }

    }


    

    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {

        Vector3 originalPosition = transform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float percentComplete = elapsed / duration;
            // Faster damping
            float damper = Mathf.Clamp01(1.0f - (percentComplete * percentComplete * percentComplete));

            float x = Random.Range(-1f, 1f) * magnitude * damper;
            float y = Random.Range(-1f, 1f) * magnitude * damper;

            transform.localPosition = new Vector3(originalPosition.x + x, originalPosition.y + y, originalPosition.z);

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = new Vector3(0f, 0f, -10f);
    }
}
