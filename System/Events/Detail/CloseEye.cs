using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[System.Serializable]
[CreateAssetMenu(fileName = "CloseEye", menuName = "Events/CloseEye")]
public class CloseEye : BasicEvent
{
    Sequence sequence;

    public override bool Activate()
    {
        sequence = DOTween.Sequence();
        sequence.AppendCallback(() => IngameUIManager.Instance.CloserOC(true));
        sequence.AppendCallback(() => IngameUIManager.Instance.FrontBFade(true, 1f));
        sequence.AppendInterval(4f);
        sequence.AppendCallback(() => IngameUIManager.Instance.FrontBFade(false, 1f));
        sequence.AppendCallback(() => IngameUIManager.Instance.CloserOC(false));
        return true;
    }
}
