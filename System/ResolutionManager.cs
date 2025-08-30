using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResolutionManager : MonoBehaviour
{
    public static ResolutionManager Instance;

    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;

    private List<Resolution> finalResolutions = new();
    private List<string> options = new();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //  수동 추가할 해상도 목록 (16:9 기준)
    private readonly Vector2Int[] forcedResolutions = new Vector2Int[]
    {
        new Vector2Int(3840, 2160),
        new Vector2Int(2560, 1440),
        new Vector2Int(1920, 1080),
        new Vector2Int(1600, 900),
        new Vector2Int(1280, 720)
    };

    private void Start()
    {
        InitializeResolutionOptions();
        InitializeFullscreenToggle();
    }

    private void InitializeResolutionOptions()
    {
        Resolution[] systemRes = Screen.resolutions;
        HashSet<string> uniqueLabels = new();

        //  시스템 해상도 중 16:9만 필터링
        foreach (var res in systemRes)
        {
            if (Is16By9(res.width, res.height))
            {
                string label = $"{res.width} x {res.height}";
                if (!uniqueLabels.Contains(label))
                {
                    finalResolutions.Add(res);
                    uniqueLabels.Add(label);
                }
            }
        }

        //  수동 해상도 추가
        foreach (var res in forcedResolutions)
        {
            string label = $"{res.x} x {res.y}";
            if (!uniqueLabels.Contains(label))
            {
                //finalResolutions.Add(new Resolution { width = res.x, height = res.y });
                //uniqueLabels.Add(label);
            }
        }

        //  해상도 정렬 (높은 순)
        finalResolutions.Sort((a, b) => b.width.CompareTo(a.width));

        resolutionDropdown.ClearOptions();
        options.Clear();

        int currentResolutionIndex = 0;
        for (int i = 0; i < finalResolutions.Count; i++)
        {
            var res = finalResolutions[i];
            string option = $"{res.width} x {res.height}";
            options.Add(option);

            if (res.width == Screen.currentResolution.width &&
                res.height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);

        int savedIndex = PlayerPrefs.GetInt("resolutionIndex", currentResolutionIndex);
        if (savedIndex < 0 || savedIndex >= finalResolutions.Count)
        {
            Debug.LogWarning($"Saved resolution index ({savedIndex}) is out of range. Resetting to 0.");
            savedIndex = 0;
        }

        resolutionDropdown.value = savedIndex;
        resolutionDropdown.RefreshShownValue();

        SetResolution(savedIndex); // 초기 해상도 적용
        resolutionDropdown.onValueChanged.AddListener(SetResolution);
    }

    private void InitializeFullscreenToggle()
    {
        bool isFullscreen = PlayerPrefs.GetInt("isFullscreen", Screen.fullScreen ? 1 : 0) == 1;
        fullscreenToggle.isOn = isFullscreen;
        SetFullscreen(isFullscreen); // 초기 상태 반영
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
    }

    private void SetResolution(int index)
    {
        var res = finalResolutions[index];
        bool isFullscreen = fullscreenToggle.isOn;

        Screen.SetResolution(res.width, res.height, isFullscreen);

        PlayerPrefs.SetInt("resolutionIndex", index);
        PlayerPrefs.Save();

        Debug.Log($"해상도 변경: {res.width} x {res.height} / 전체화면: {isFullscreen}");
    }

    private void SetFullscreen(bool isFullscreen)
    {
        var res = finalResolutions[resolutionDropdown.value];

        Screen.SetResolution(res.width, res.height, isFullscreen);

        PlayerPrefs.SetInt("isFullscreen", isFullscreen ? 1 : 0);
        PlayerPrefs.Save();

        Debug.Log($"전체화면 모드 변경: {(isFullscreen ? "켜짐" : "꺼짐")}");
    }

    //  16:9 비율 여부 검사
    private bool Is16By9(int width, int height)
    {
        float ratio = (float)width / height;
        return Mathf.Abs(ratio - (16f / 9f)) < 0.01f;
    }
}
