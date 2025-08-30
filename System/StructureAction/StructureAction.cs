using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Net;
using UnityEngine.Device;

public static class StructureAction
{

    public static void Action(LineCell target, Structure caster)
    {
        //ActionQueueManager.Instance.EnqueueVoidAction(() => caster.PlayAnimation("IsMelee", true));

        ActionQueueManager.Instance.EnqueueVoidCallback((callback) => CameraIn(target, caster, callback));

        //ActionQueueManager.Instance.EnqueueVoidCallback((callback) => Motion(target, caster, callback));

        ActionQueueManager.Instance.EnqueueVoidAction(() => Motion(target, caster));

        //ActionQueueManager.Instance.EnqueueVoidCallback((callback) => CameraOut(target, caster, callback));

    }

    

    public static void FailAction(Structure caster)
    {
        ActionQueueManager.Instance.EnqueueVoidCallback((callback) => Fail(caster, callback));
    }

    public static void Fail(Structure caster, Action callback)
    {
        Sequence sequence = DOTween.Sequence();
        float direction;
        Vector3 origin = caster.transform.position;
        if (caster.structureType == StructureType.Enemy)
        {
            direction = -1;
        }
        else
        {
            direction = 1;
        }
        sequence.Append(caster.transform.DOMove(caster.transform.position + Vector3.right * direction * 0.5f, 0.1f));
        //sequence.AppendCallback(() => ObjectPool.Instance.Pull("DemageNumber", caster.transform.position + new Vector3(0.5f, 0.5f, 0f), new Vector3(0.3f, 0.3f, 0.3f), Quaternion.identity).GetComponent<HitNumber>().SetUp("miss"));
        sequence.AppendCallback(() => ObjectPool.Instance.damageNumber.Spawn(caster.transform.position + new Vector3(0.5f, 0.5f, 0f), LocalizationManager.GetLocalizedText("Avoid-Exception")).SetColor(Color.white));
        sequence.Append(caster.transform.DOMove(origin, 0.1f));
        sequence.OnComplete(() => callback?.Invoke());
    }


    public static void PublicReturns(Structure caster)
    {
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() =>
        {
            if (caster == null || caster.state == State.Die || caster.cell == null)
            {
                Return(); // 안전한 Return
            }
            else
            {
                Return(caster); // 살아있고 셀도 정상일 때만
                //caster.MeleeEvent(); // <- 이것도 여기서 해야 정확함
            }
        }, 0.35f);
    }

    public static void Return(Structure caster)
    {
        RMotion(caster);
    }

    public static void Return()
    {
        RMotion();
    }

    public static void RMotion(Structure caster)
    {

        if (caster == null)
        {
            Debug.LogError("RMotion Error: caster is null");
            return;
        }
        if (caster.rendering == null)
        {
            Debug.LogError("RMotion Error: caster.rendering is null");
            return;
        }
        if (caster.cell == null)
        {
            Debug.LogError("RMotion Error: caster.cell is null");
            return;
        }

        caster.PlayAnimation("IsMelee", false);
        caster.rendering.OrderDown();
        caster.transform.DOMove(caster.cell.transform.position, 0.35f);
        CameraZoomIn.Instance.ZoomIn(new Vector3(0, 0f, Camera.main.transform.position.z), 5, 0.7f, 0.65f, null, false);
    }

    public static void RMotion()
    {
        CameraZoomIn.Instance.ZoomIn(new Vector3(0, 0f, Camera.main.transform.position.z), 5, 0.7f, 0.65f, null, false);
    }

    static void CameraIn(LineCell target, Structure caster, Action callback)
    {
        caster.PlayAnimation("IsMelee", true);

        AudioManager.Instance.Play("Dash");
        Sequence
            sequence = DOTween.Sequence();
        float zoomInSize = 5 * 0.4f; // 예시로 현재 크기의 절반으로 줌 인

        caster.rendering.OrderUp();

        if (caster.isEnemy)
        {
            sequence.Append(caster.transform.DOMove(target.transform.position + Vector3.right * 0.8f, 0.3f));
        }
        else
        {
            sequence.Append(caster.transform.DOMove(target.transform.position + Vector3.left * 0.8f, 0.3f));
        }


        //Camera.main.transform.DOMove(new Vector3(target.transform.position.x, target.transform.position.y, Camera.main.transform.position.z), 0.1f);
        //DOTween.To(() => Camera.main.orthographicSize, x => Camera.main.orthographicSize = x, zoomInSize, 0.1f);

        
        CameraZoomIn.Instance.ZoomIn(target.transform.position, zoomInSize, 0.25f, 0.25f, callback, true);
    }



    static void Motion(LineCell target, Structure caster)
    {
        
        Sequence
            sequence = DOTween.Sequence();

        //float zoomInSize = 5 * 0.3f; // 예시로 현재 크기의 절반으로 줌 인

        //Camera.main.transform.DOMove(new Vector3(target.transform.position.x, target.transform.position.y, Camera.main.transform.position.z), 0.1f);
        //DOTween.To(() => Camera.main.orthographicSize, x => Camera.main.orthographicSize = x, zoomInSize, 0.1f);

        //CameraZoomIn.Instance.ZoomIn(target.transform.position, zoomInSize, 0.05f, 0.03f);
        sequence.AppendInterval(0.01f);
        sequence.AppendCallback(() => SpeedManager.Instance.SetTempSpeed(0.03f));
        //Time.timeScale = 0.02f;
        if (caster.isEnemy)
        {
            sequence.Append(caster.transform.DOMove(target.transform.position + Vector3.right * 0.6f, 0.03f));
        }
        else
        {
            sequence.Append(caster.transform.DOMove(target.transform.position + Vector3.left * 0.6f, 0.03f));
        }

        DOVirtual.DelayedCall(0.3f, () =>
        {
            //Time.timeScale = 1f;
            SpeedManager.Instance.SetUnFix();
        }).SetUpdate(true);


        sequence.AppendCallback(() =>
        {
        });
        sequence.AppendCallback(() =>
        {
            //callback?.Invoke();
            //CameraZoomIn.Instance.ZoomIn(new Vector3(0, 0f, Camera.main.transform.position.z), 5, 1f, 1.5f);
        });

        //sequence.Append(DOTween.To(() => Camera.main.orthographicSize, x => Camera.main.orthographicSize = x, 5, 2f));
        //sequence.Join(Camera.main.transform.DOMove(new Vector3(0, 0f, Camera.main.transform.position.z), 1f));


        // DOTween에 의한 시퀀스 실행
        //sequence.Play();
    }

    static void CameraOut(LineCell target, Structure caster, Action callback)
    {
        CameraZoomIn.Instance.ZoomIn(new Vector3(0, 0f, Camera.main.transform.position.z), 5, 1f, 1f, callback, true);


    }
   
}
