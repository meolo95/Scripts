using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class CommandIcon : MonoBehaviour
{
    //public GameObject movePanel;
    public GameObject unMove;
    public GameObject move;


    //public GameObject targetPanel;
    public GameObject unTarget;
    public GameObject target;

    public GameObject leftMouse;
    public GameObject rightMouse;

    public CanvasGroup leftCanvas;
    public CanvasGroup rightCanvas;

    //public GameObject instructionMark;
    //public GameObject nonInstructionMark;


    public void Setup()
    {
    }

    public void SetInstructMark(bool check)
    {
        if (check)
        {
            //instructionMark.SetActive(false);
            //nonInstructionMark.SetActive(false);
        }
        else
        {
            //instructionMark.SetActive(true);
            //nonInstructionMark.SetActive(true);
        }
    }
    public void InstructOff()
    {
        //instructionMark.SetActive(false);
        //nonInstructionMark.SetActive(false);
    }


    Sequence sequence;

    public void Emphasize()
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }

        sequence = DOTween.Sequence();



        sequence.AppendCallback(() => leftMouse.SetActive(true));
        sequence.AppendCallback(() => rightMouse.SetActive(true));

        sequence.AppendCallback(() => leftCanvas.DOFade(1f, 0.5f));
        sequence.AppendCallback(() => rightCanvas.DOFade(1f, 0.5f));

        sequence.AppendInterval(4f);


        sequence.AppendCallback(() => leftCanvas.DOFade(0f, 0.5f));
        sequence.AppendCallback(() => rightCanvas.DOFade(0f, 0.5f));

        sequence.AppendInterval(0.5f);

        sequence.AppendCallback(() => leftMouse.SetActive(false));
        sequence.AppendCallback(() => rightMouse.SetActive(false));
    }

    public void SetCursor(bool check)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                return;
            }
        }

        leftMouse.SetActive(check);
        rightMouse.SetActive(check);
        leftCanvas.DOFade(1f, 0f);
        rightCanvas.DOFade(1f, 0f);
    }


    public void IsMyTurn(bool check)
    {
        //movePanel.SetActive(check);
    }

    public void SetMove(bool check)
    {
        if (check)
        {
            unMove.SetActive(false);
            move.SetActive(true);
        }
        else
        {
            move.SetActive(false);
            unMove.SetActive(true);
        }
    }

    public void IsTargeting(bool isTargeting)
    {
        //targetPanel.SetActive(isTargeting);
    }

    public void SetTarget(bool check)
    {
        if (check)
        {
            unTarget.SetActive(false);
            target.SetActive(true);
        }
        else
        {
            target.SetActive(false);
            unTarget.SetActive(true);
        }
    }
}
