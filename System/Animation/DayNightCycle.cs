using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using DG.Tweening;
using UnityEngine.UIElements;

public class DayNightCycle : MonoBehaviour
{
    [Header("Light Settings")]
    public Light2D backgroundLight;    // 배경 밝기 조정
    public float dayIntensity = 1f;    // 낮의 밝기
    public float nightIntensity = 0.2f; // 밤의 밝기
    public Color dayLightColor = Color.white;  // 낮에 적용될 라이트 색상
    public Color nightLightColor = Color.blue; // 밤에 적용될 라이트 색상

    [Header("Sky Settings")]
    public SpriteRenderer skyRenderer; // 하늘의 색상
    public Color daySkyColor = Color.cyan;
    public Color nightSkyColor = new Color(0.1f, 0.1f, 0.35f); // 밤 하늘의 어두운 색

    [Header("Windows Settings")]
    public SpriteRenderer[] windowsRenderers; // 창문들
    public Color dayWindowColor = new Color(1f, 1f, 1f, 0.5f); // 낮의 창문 색
    public Color nightWindowColor = new Color(1f, 1f, 0f, 0.8f); // 밤의 창문 색 (노란빛)

    [Header("Cloud Settings")]
    public ParticleSystem cloudParticles; // 구름 입자 시스템
    public Gradient dayCloudGradient; // 낮의 구름 색 그라데이션
    public Gradient nightCloudGradient; // 밤의 구름 색 그라데이션

    [Header("Cycle Settings")]
    public float transitionDuration = 5f; // 낮과 밤 사이의 전환 시간
    private bool isDay = true; // 현재 낮인지 밤인지 확인용
    public float DayTime;
    public float NightTime;

    private void Start()
    {
        // 처음 시작 시 낮에서 시작
        StartDayNightCycle();
    }

    public void StartDayNightCycle()
    {
        if (isDay)
        {
            // 낮에서 밤으로 전환
            TransitionToNight();
        }
        else
        {
            // 밤에서 낮으로 전환
            TransitionToDay();
        }
    }

    private void TransitionToDay()
    {
        isDay = true;

        // 배경 밝기 (밤 -> 낮)
        DOTween.To(() => backgroundLight.intensity, x => backgroundLight.intensity = x, dayIntensity, transitionDuration);
        DOTween.To(() => backgroundLight.color, x => backgroundLight.color = x, dayLightColor, transitionDuration);  // 색상 서서히 변경

        // 하늘 색상 (밤 -> 낮)
        skyRenderer.DOColor(daySkyColor, transitionDuration);

        // 창문 색상 변경 (밤 -> 낮)
        foreach (SpriteRenderer window in windowsRenderers)
        {
            window.DOColor(dayWindowColor, transitionDuration);
        }

        // 구름 색상 변경 (밤 -> 낮)
        ChangeCloudColor(nightCloudGradient, dayCloudGradient);

        // 일정 시간 후 다시 밤으로 전환
        Invoke("TransitionToNight", transitionDuration + DayTime); // 낮을 유지하는 시간
    }

    private void TransitionToNight()
    {
        isDay = false;

        // 배경 밝기 (낮 -> 밤)
        DOTween.To(() => backgroundLight.intensity, x => backgroundLight.intensity = x, nightIntensity, transitionDuration);
        DOTween.To(() => backgroundLight.color, x => backgroundLight.color = x, nightLightColor, transitionDuration);  // 색상 서서히 변경

        // 하늘 색상 (낮 -> 밤)
        skyRenderer.DOColor(nightSkyColor, transitionDuration);

        // 창문 색상 변경 (낮 -> 밤)
        foreach (SpriteRenderer window in windowsRenderers)
        {
            window.DOColor(nightWindowColor, transitionDuration);
        }

        // 구름 색상 변경 (낮 -> 밤)
        ChangeCloudColor(dayCloudGradient, nightCloudGradient);

        // 일정 시간 후 다시 낮으로 전환
        Invoke("TransitionToDay", transitionDuration + NightTime); // 밤을 유지하는 시간
    }

    private void ChangeCloudColor(Gradient startGradient, Gradient endGradient)
    {
        var colorOverLifetime = cloudParticles.colorOverLifetime;
        colorOverLifetime.enabled = true;

        // DOTween을 사용하여 그라데이션 전환 애니메이션
        DOTween.To(() => 0f, x =>
        {
            var color = new Gradient();
            color.SetKeys(
                LerpGradient(startGradient, endGradient, x).colorKeys,
                LerpGradient(startGradient, endGradient, x).alphaKeys
            );
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(color);
        }, 1f, transitionDuration);
    }

    // 두 개의 그라데이션을 보간하는 함수
    private Gradient LerpGradient(Gradient a, Gradient b, float t)
    {
        Gradient result = new Gradient();
        GradientColorKey[] colorKeys = new GradientColorKey[a.colorKeys.Length];
        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[a.alphaKeys.Length];

        for (int i = 0; i < colorKeys.Length; i++)
        {
            colorKeys[i].color = Color.Lerp(a.colorKeys[i].color, b.colorKeys[i].color, t);
            colorKeys[i].time = Mathf.Lerp(a.colorKeys[i].time, b.colorKeys[i].time, t);
        }

        for (int i = 0; i < alphaKeys.Length; i++)
        {
            alphaKeys[i].alpha = Mathf.Lerp(a.alphaKeys[i].alpha, b.alphaKeys[i].alpha, t);
            alphaKeys[i].time = Mathf.Lerp(a.alphaKeys[i].time, b.alphaKeys[i].time, t);
        }

        result.SetKeys(colorKeys, alphaKeys);
        return result;
    }



}
