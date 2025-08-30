using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DefaultTmpFont : MonoBehaviour
{
    public static DefaultTmpFont Instance;

    [SerializeField] private TMP_FontAsset fontKorean;
    [SerializeField] private TMP_FontAsset fontEnglish;
    [SerializeField] private TMP_FontAsset fontJapanese;
    [SerializeField] private TMP_FontAsset fontChinese;

    private TMP_FontAsset currentFont;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 씬 로딩 시마다 폰트 재적용
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ChangeFontByLanguage(string lang)
    {
        currentFont = lang switch
        {
            "ko" => fontKorean,
            "eng" => fontEnglish,
            "jpn" => fontJapanese,
            "cn" => fontChinese,
            _ => fontEnglish
        };

        //TMP_Settings.defaultFontAsset = currentFont;

        ApplyFontToAllExistingTMPs();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyFontToAllExistingTMPs();
    }

    private void ApplyFontToAllExistingTMPs()
    {
        foreach (var tmp in FindObjectsOfType<TextMeshProUGUI>(true))
        {
            tmp.font = currentFont; // 기본 폰트 재참조
        }

        foreach (var tmp in FindObjectsOfType<TextMeshPro>(true))
        {
            tmp.font = currentFont; // 기본 폰트 재참조
        }
    }
}
