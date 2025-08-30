using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class BattleUI : UIPanel
{
    public TextMeshProUGUI text;


    public UIBasic panel;

    public UIBasic textPanelBattleStart;
    public UIBasic textPanelPlayer;
    public UIBasic textPanelAlly;
    public UIBasic textPanelEnemy;
    

    public void Open(int x, int y, Vector2 origin, ETurn turn = ETurn.ReadyTurn, float delay = 0f)
    {
        UIBasic tempPanel = null;
        switch (turn)
        {
            case ETurn.ReadyTurn:
                tempPanel = textPanelBattleStart;
                break;

            case ETurn.Myturn:
                tempPanel = textPanelPlayer;
                break;

            case ETurn.AlliesTurn:
                tempPanel = textPanelAlly;
                break;

            case ETurn.EnemyTurn:
                tempPanel = textPanelEnemy;
                break;
        }
        

        mySequence = DOTween.Sequence();

        mySequence.AppendInterval(delay);
        mySequence.AppendCallback(() => panel.OpenScale(1f, 0f, 1f, 1f, 0.35f));
        mySequence.AppendCallback(() => tempPanel.OpenScale(1.4f, 1.4f, 1f, 1f, 0.35f));
        mySequence.AppendInterval(0.7f);

        mySequence.AppendCallback(() =>
        {
            //BackPanel.CloseScale(1f, 0.5f, 0.3f);

            panel.CloseScale(0.7f, 0f, 0.5f);
            tempPanel.Close(0f, 0f, 0.5f);

        });
    }



    public void Close(float pos, float time)
    {
        DG.Tweening.Sequence closeSequence = DOTween.Sequence();

        //gameObject.SetActive(false);
        //backPanel.gameObject.SetActive(false);
        closeSequence.Append(rectTransform.DOAnchorPosX(pos, time));
        Fade(canvas, 0.1f, time);
        Fade(backPanel, 0f, time + 0.2f);

        closeSequence.AppendCallback(() =>
        {
            SetOff(-pos);
        }
            );
        //rectTransform.DOAnchorPos(origin.position, 0f);
    }

    public void SetOff(float pos)
    {
        gameObject.SetActive(false);
        backPanel.gameObject.SetActive(false);
        rectTransform.DOAnchorPosX(pos, 0f);

    }

    public override void Fade(CanvasGroup canvas, float endValue, float duration = 0f)
    {
        canvas.DOFade(endValue, duration);
    }
}
