using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TurnButton : MonoBehaviour
{
    public Image Outline;

    public Image[] Gems;

    public RectTransform panel;
    public RectTransform spike;
    public RectTransform frame;

    public RectTransform middleFrame;

    public Color[] colors;

    public UIBasic player;
    public UIBasic Allies;
    public UIBasic Enemy;

    public Gradient[] greenGradients;
    public Gradient[] blueGradients;
    public Gradient[] redGradients;

    public Gradient[] nonGradients;

    public Gradient[] blackGradients;

    public ParticleSystem[] particles;

    public GameObject outline;


    private void Update()
    {
        if (TurnManager.Instance.turn == ETurn.ReadyTurn)
        {
            if (PlayerManager.Instance.IsPlayerIn())
            {
                SetWhite();

            }
            else
            {
                SetBlack();
            }
        }

        SetUse();
    }

    void SetUse()
    {
        if (TurnManager.Instance.turn == ETurn.Myturn)
        {
            if (locker.isLocked)
            {
                outline.SetActive(false);
                return;
            }
            outline.SetActive(true);
        }
        else
        {
            outline.SetActive(false);
        }
    }

    public void Setup()
    {
        SetColor(3);

        player.Open(0f, 0f, 1f);
        Allies.Close(1f);
        Enemy.Close(1f);

        SetRotate(-240f);

    }


    public void SetBlack()
    {
        SetColor(3);
    }

    public void SetWhite()
    {
        SetColor(4);

    }

    public Locker locker;

    public void OnClick()
    {
        if (!locker.isLocked)
        {
            TurnManager.Instance.OnClickTurn();
        }
    }


    public void SetTurn(ETurn turn)
    {

        switch (turn)
        {
            case ETurn.Myturn:

                player.Open(0f, 0f, 1f);
                Allies.Close(1f);
                Enemy.Close(1f);

                SetColor(0);
                SetRotate(0f);
                break;

            case ETurn.AlliesTurn:

                Allies.Open(0f, 0f, 1f);
                player.Close(1f);
                Enemy.Close(1f);

                SetColor(1);
                SetRotate(-120f);
                break;

            case ETurn.EnemyTurn:

                Enemy.Open(0f, 0f, 1f);
                player.Close(1f);
                Allies.Close(1f);

                SetColor(2);
                SetRotate(-240f);
                break;

        }
    }

    public void SetColor(int index)
    {
        Outline.DOColor(colors[index], 1f);

        SetParticleColor(index);

        foreach (var gem in Gems)
        {
            gem.DOColor(colors[index], 1f);
        }
    }

    public void SetParticleColor(int index)
    {
        switch (index)
        {
            case 0: // Green
                ApplyGradientToParticles(particles, greenGradients);
                break;
            case 1: // Blue
                ApplyGradientToParticles(particles, blueGradients);
                break;
            case 2: // Red
                ApplyGradientToParticles(particles, redGradients);
                break;
            case 3:
                ApplyGradientToParticles(particles, blackGradients);
                break;
            case 4:
                ApplyGradientToParticles(particles, nonGradients);
                break;
        }
    }

    // Helper 메서드: ParticleSystem에 Gradient를 적용
    private void ApplyGradientToParticles(ParticleSystem[] targetParticles, Gradient[] gradients)
    {
        for (int i = 0; i < targetParticles.Length; i++)
        {
            if (i < gradients.Length)
            {
                var colorOverLifetime = targetParticles[i].colorOverLifetime;
                colorOverLifetime.enabled = true; // Color Over Lifetime 활성화
                colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradients[i]);
            }
        }
    }


    Sequence sequence;

    public void SetRotate(float input)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }


        sequence = DOTween.Sequence();

        sequence.Append(panel.DORotate(new Vector3(0f, 0f, input), 1.75f)).SetEase(Ease.Linear);
        sequence.Join(spike.DORotate(new Vector3(0f, 0f, input), 1.25f)).SetEase(Ease.Linear);
        sequence.Join(frame.DORotate(new Vector3(0f, 0f, -input), 2f)).SetEase(Ease.Linear);
        sequence.Join(middleFrame.DORotate(new Vector3(0f, 0f, -input), 1.5f)).SetEase(Ease.Linear);
    }

    public void ChangeGem(ETurn turn)
    {

        switch (turn)
        {
            case ETurn.Myturn:

                player.Open(0f, 0f, 1f);
                Allies.Close(1f);
                Enemy.Close(1f);

                SetRotate(0f);
                break;

            case ETurn.AlliesTurn:

                Allies.Open(0f, 0f, 1f);
                player.Close(1f);
                Enemy.Close(1f);

                SetColor(1);
                SetRotate(-120f);
                break;

            case ETurn.EnemyTurn:

                Enemy.Open(0f, 0f, 1f);
                player.Close(1f);
                Allies.Close(1f);

                SetColor(2);
                SetRotate(-240f);
                break;

        }

        player.Open(0f, 0f, 1f);
        player.Close(1f);

        Allies.Open(0f, 0f, 1f);
        Allies.Close(1f);

        Enemy.Open(0f, 0f, 1f);
        Enemy.Close(1f);
    }
}
