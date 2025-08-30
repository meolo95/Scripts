using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.IO;
using Unity.VisualScripting;

public class LocalizationManager : MonoBehaviour
{
    private static LocalizationManager _instance;
    public static LocalizationManager Instance => _instance;

    private static Dictionary<string, Dictionary<string, string>> allLocalizedTexts = new();
    private static Dictionary<string, string> currentLocalizedText;

    private static Dictionary<string, KeywordDictionary> keywordDictionary = new();

    public TMP_Dropdown dropdown;

    private string currentLanguage = "eng";
    private readonly string[] languageCodes = { "eng", "ko", "jpn", "cn" };

    public static event System.Action OnLanguageChanged;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);

            if (PlayerPrefs.HasKey("language"))
            {
                currentLanguage = PlayerPrefs.GetString("language");
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Setup();
    }

    public void Setup()
    {
        LoadAllLocalizationData();

        GenerateAllKeywordDictionaries();

        SetLanguage(currentLanguage);

        dropdown.ClearOptions();
        dropdown.AddOptions(new List<string> { "English", "ÇÑ±¹¾î", "ìíÜâåÞ", GetLocalizedText("SimplifiedChinese") });

        int currentIndex = System.Array.IndexOf(languageCodes, GetCurrentLanguage());
        if (currentIndex >= 0)
            dropdown.value = currentIndex;

        dropdown.onValueChanged.AddListener(LanguageChanged);

        //DefaultTmpFont.Instance.ChangeFontByLanguage(currentLanguage);

        //GenerateAllKeywordDictionaries();
    }

    void LanguageChanged(int index)
    {
        string selectedLang = languageCodes[index];

        //DefaultTmpFont.Instance.ChangeFontByLanguage(selectedLang);

        SetLanguage(selectedLang);

        PlayerPrefs.SetString("language", selectedLang);
        PlayerPrefs.Save();


        Debug.Log($"Language changed to: {selectedLang}");
    }

    public void ReadLine(string path)
    {
        string[] lang = { "eng", "ko", "jpn", "cn" };

        


        string resourcePath = $"LocalizationSO/{path}";
        TextAsset csvFile = Resources.Load<TextAsset>(resourcePath);

        if (csvFile == null)
        {
            Debug.LogWarning($"Localization file not found: {resourcePath}");
            return;
        }

        for ( int i = 0; i < lang.Length; i++)
        {
            var langDict = new Dictionary<string, string>();

            using (StringReader reader = new StringReader(csvFile.text))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = ParseCsvLine(line);
                    if (parts.Length < 2) continue;

                    string key = parts[0].Trim();
                    string value = parts[i + 1].Trim().Replace("\\n", "\n");

                    langDict[key] = value;
                }
            }


            foreach (var kvp in langDict)
            {
                allLocalizedTexts[lang[i]][kvp.Key] = kvp.Value;
            }
        }


    }


    private void LoadAllLocalizationData()
    {
        string[] languages = { "eng", "ko", "jpn", "cn" };
        string[] filePrefixes = {
            //"Localization_",
            //"LocalizationEvent_",
            //"LocalizationBehavior_",
            //"LocalizationException_",
            //"LocalizationCard_",
            //"LocalizationRelic_"
        };

        foreach (string lang in languages)
        {
            var langDict = new Dictionary<string, string>();

            foreach (string prefix in filePrefixes)
            {
                string resourcePath = $"LocalizationSO/{lang}/{prefix}{lang}";
                TextAsset csvFile = Resources.Load<TextAsset>(resourcePath);

                if (csvFile == null)
                {
                    Debug.LogWarning($"Localization file not found: {resourcePath}");
                    continue;
                }

                using (StringReader reader = new StringReader(csvFile.text))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = ParseCsvLine(line);
                        if (parts.Length < 2) continue;

                        string key = parts[0].Trim();
                        string value = parts[1].Trim().Replace("\\n", "\n");

                        langDict[key] = value;
                    }
                }
            }

            allLocalizedTexts[lang] = langDict;
        }

        ReadLine("Localization_public");
        ReadLine("LocalizationRelic_public");
        ReadLine("LocalizationCard_public");
        ReadLine("LocalizationKeyword_public");
        ReadLine("LocalizationException_public");
        ReadLine("LocalizationEvent_public");
        ReadLine("LocalizationBehavior_public");
        ReadLine("LocalizationUIKeyword_public");
        ReadLine("LocalizationEnemy_public");

        Debug.Log("All localization data loaded from Resources.");


    }

    public static void SetLanguage(string language)
    {
        if (_instance != null && allLocalizedTexts.ContainsKey(language))
        {
            _instance.currentLanguage = language;
            currentLocalizedText = allLocalizedTexts[language];

            int index = System.Array.IndexOf(_instance.languageCodes, language);
            //ToolTipManager.Instance.SetLanguage(index);
            ToolTipManager.Instance.SetLanguage(keywordDictionary[language]);

            OnLanguageChanged?.Invoke();
        }
        else
        {
            Debug.LogError($"Language not found: {language}");
        }
    }

    public static string GetLocalizedText(string key)
    {
        if (currentLocalizedText != null && currentLocalizedText.TryGetValue(key, out string value))
        {
            return value;
        }
        return "[MISSING]";
    }

    public static string GetCurrentLanguage()
    {
        return _instance?.currentLanguage ?? "eng";
    }

    private string[] ParseCsvLine(string line)
    {
        List<string> parts = new();
        bool insideQuotes = false;
        string currentPart = "";

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                if (insideQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    currentPart += '"';
                    i++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (c == ',' && !insideQuotes)
            {
                parts.Add(currentPart);
                currentPart = "";
            }
            else
            {
                currentPart += c;
            }
        }

        if (currentPart.Length > 0) parts.Add(currentPart);
        return parts.ToArray();
    }

    private KeywordList _keywordList;
    public KeywordList baseKeywordList => _keywordList ??= AddressableManager.Instance.GetCached<KeywordList>("KeywordListTrue");

    public void GenerateAllKeywordDictionaries()
    {
        keywordDictionary.Clear();

        foreach (var (langKey, localizedDict) in allLocalizedTexts)
        {
            KeywordDictionary dict = new KeywordDictionary();

            List<TooltipContent> localizedKeywords = new();
            foreach (var k in baseKeywordList.keywords)
            {
                TooltipContent t = new TooltipContent
                {
                    header = localizedDict[k.header],
                    content = localizedDict[k.content],
                    //frontNumber = localizedDict[k.frontNumber],
                    //backNumber = localizedDict[k.backNumber],
                    frontImage = k.frontImage,
                    backImage = k.backImage
                };
                localizedKeywords.Add(t);
            }

            List<KeywordCard> localizedCards = new();
            foreach (var c in baseKeywordList.cards)
            {
                KeywordCard card = new KeywordCard
                {
                    header = localizedDict[c.header],
                    relatedProperty = c.relatedProperty
                };
                localizedCards.Add(card);
            }

            dict.keywords = localizedKeywords.ToArray();
            dict.cards = localizedCards.ToArray();
            //keywordDictionary.Add(dict);

            keywordDictionary[langKey] = dict;
        }
    }
}