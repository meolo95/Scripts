using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedManager : MonoBehaviour
{
    public static SpeedManager Instance { get; private set; }

    float currentScale = 1f;

    private void Awake()
    {
        // 싱글턴 패턴 보장
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // 씬 전환 시에도 유지
    }


    /// <summary>
    /// 배속을 설정하는 메서드
    /// </summary>
    public void SetSpeed(float scale)
    {
        currentScale = Mathf.Clamp(scale, 0f, 5f); // 0~5배속 제한 (원하면 조정 가능)
        ApplySpeed();
    }

    /// <summary>
    /// 현재 배속 값 반영
    /// </summary>
    private void ApplySpeed()
    {
        if (isFixed)
        {
            return;
        }
        Time.timeScale = currentScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
        // 물리 엔진(FixedUpdate)도 배속에 맞춰줌
    }

    /// <summary>
    /// 현재 배속을 가져오기
    /// </summary>
    public float GetSpeed()
    {
        return currentScale;
    }

    bool isFixed;
    float tempScale;
    public void SetTempSpeed(float scale)
    {
        isFixed = true;
        tempScale = scale;

        Time.timeScale = tempScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
    }

    public void SetUnFix()
    {
        isFixed = false;
        ApplySpeed();
    }

    public void LoadSpeedFromPrefs()
    {
        int isSpeedOn = PlayerPrefs.GetInt("SetSpeed", 0);
        if (isSpeedOn == 1)
            SetSpeed(2f); // 원하는 배속 값 (예: 2배속)
        else
            SetSpeed(1f); // 기본 속도
    }
}
