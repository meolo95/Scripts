using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move
{
    Transform trans;
    public Move(Transform trans)
    {
        this.trans = trans;
    }

    public void BasicMove(Trs trs, float dotweenTime = 0)
    {
        trans.DOKill();
        trans.DOMove(trs.pos, dotweenTime);
        trans.DORotateQuaternion(trs.rot, dotweenTime);
        trans.DOScale(trs.scl, dotweenTime);
    }

    public void BasicMoveRandom(Trs trs, float dotweenTime = 0)
    {
        trans.DOKill();
        Vector3 pos = Utils.RandomPos(4f, 2f, 3f, trs.pos.z);
        trans.DOMove(pos, dotweenTime);
        trans.DORotateQuaternion(trs.rot, dotweenTime);
        trans.DOScale(trs.scl, dotweenTime);
    }

    public void MoveImmediate(Trs trs, float dotweenTime = 0)
    {
        //trans.DOMove(trs.pos, dotweenTime);
        trans.DOKill();
        trans.position = trs.pos;
        trans.DORotateQuaternion(trs.rot, dotweenTime);
        trans.DOScale(trs.scl, dotweenTime);
    }

    public void MoveNow(Trs trs)
    {

        trans.DOMove(trs.pos, 0f);
        trans.DORotateQuaternion(trs.rot, 0f);
        trans.DOScale(trs.scl, 0f);
    }

    public void MoveLinear(Trs trs, float linearNum, float dotweenTime = 0)
    {
        Vector3 startPos = trans.position;
        Vector3 endPos = trs.pos;

        Vector3 controlPoint = (startPos + endPos) / 2f;
        controlPoint.y += linearNum ;

        Vector3[] path = new Vector3[] { startPos, controlPoint, endPos };


        trans.DOPath(path, dotweenTime, PathType.CatmullRom)
             .SetEase(Ease.Linear);

        trans.DORotateQuaternion(trs.rot, dotweenTime);
        trans.DOScale(trs.scl, dotweenTime);
    }
}
